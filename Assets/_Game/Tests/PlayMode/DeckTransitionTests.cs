#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using Game.Combat;
using Game.Enemies;
using Game.Items;
using Game.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Game.Tests.PlayMode
{
    public sealed class DeckTransitionTests
    {
        private const string StartDeck = "Assets/_Game/Scenes/PrototypeMovement.unity";
        private const string ForwardDeck = "Assets/_Game/Scenes/PrototypeForwardDeck.unity";
        private const string CargoDeck = "Assets/_Game/Scenes/PrototypeCargoDeck.unity";
        private const string AftDeck = "Assets/_Game/Scenes/PrototypeAftDeck.unity";
        private const string Arena = "Assets/_Game/Scenes/AlvidaArena.unity";
        private const string AftWave = "prototype.aft-deck.gunner";
        private const string CargoWave = "prototype.cargo-deck.gunner";
        private const string ForwardWave = "prototype.forward-deck.gunner";
        private Keyboard keyboard;
        private bool previousRunInBackground;
        private InputSettings.BackgroundBehavior previousFocus;
        private InputSettings.EditorInputBehaviorInPlayMode previousRouting;
        private int destinationLoads;
        private int cargoLoads;
        private int aftLoads;
        private int arenaLoads;

        [UnitySetUp]
        public IEnumerator LoadStart()
        {
            previousRunInBackground = Application.runInBackground;
            previousFocus = InputSystem.settings.backgroundBehavior;
            previousRouting = InputSystem.settings.editorInputBehaviorInPlayMode;
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>();
            destinationLoads = 0;
            cargoLoads = 0;
            aftLoads = 0;
            arenaLoads = 0;
            SceneManager.sceneLoaded += CountDestinationLoads;
            yield return SceneManager.LoadSceneAsync(StartDeck, LoadSceneMode.Single);
            yield return Until(() => Find<LuffyMotor>().IsGrounded, "Luffy did not reach the starting deck.");
        }

        [UnityTearDown]
        public IEnumerator RestoreInput()
        {
            SceneManager.sceneLoaded -= CountDestinationLoads;
            if (keyboard != null)
                InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = previousFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = previousRouting;
            Application.runInBackground = previousRunInBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator AllObjectivesOpenOneWayExitsAndArenaRestartStartsAFreshRun()
        {
            var run = Find<PrototypeRun>();
            var exit = Find<DeckExit>();
            var body = run.GetComponent<Rigidbody2D>();
            var defense = run.GetComponent<LuffyDefense>();
            var bounds = run.GetComponent<PrototypeMovementBounds>();
            var start = bounds.SpawnPosition;

            body.position = new Vector2(start.x, -7f);
            yield return Until(() => body.position.y > -1f, "The starting deck pit did not respawn.");
            Assert.That(body.position.x, Is.EqualTo(start.x).Within(0.05f));
            Assert.That(run.State.Lives, Is.EqualTo(3));

            body.position = (Vector2)exit.transform.position + Vector2.up * 0.06f;
            yield return Until(() => Find<LuffyMotor>().IsGrounded, "Luffy did not reach the exit.");
            Assert.That(exit.IsOpen, Is.False);
            Press(Key.E);
            yield return new WaitForSeconds(0.12f);
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(StartDeck));
            Assert.That(destinationLoads, Is.Zero);
            Press();

            Hit(defense, 200f);
            yield return Until(() => run.State.Phase == RunPhase.Playing && !defense.IsInvulnerable,
                "Luffy did not recover his control after losing a life.");
            Assert.That(run.State.Lives, Is.EqualTo(2));
            Assert.That(body.position.x, Is.EqualTo(start.x).Within(0.05f));
            var pirates = Object.FindObjectsByType<PirateSwordsman>(FindObjectsSortMode.None);
            Assert.That(pirates, Has.Length.EqualTo(8));
            foreach (var pirate in pirates.Where(item => item.ProgressId.StartsWith(PrototypeEncounterProgress.DeckWave + ".", StringComparison.Ordinal)))
                Hit(pirate, 999f);
            yield return Until(() => run.Progress.IsWaveComplete(PrototypeEncounterProgress.DeckWave),
                "The original swordsman wave did not settle.");
            Assert.That(exit.IsOpen, Is.False, "The initial swordsmen alone must not open the exit.");
            yield return ClearRemaining(exit);
            var progress = run.Progress;
            var state = run.State;
            Assert.That(progress.IsZoneComplete(PrototypeEncounterProgress.DeckZone), Is.True);
            Assert.That(progress.TryGetItem(PrototypeEncounterProgress.DeckDrop, out var drop), Is.True);
            Assert.That(drop.Dropped && !drop.Collected, Is.True);

            // Keep the optional pickup away from the exit regardless of where the pirates fell.
            foreach (var pickup in Object.FindObjectsByType<RunPickup>(FindObjectsSortMode.None))
            {
                if (pickup.ItemId == PrototypeEncounterProgress.DeckDrop)
                    pickup.transform.position = new Vector3(start.x + 2f, -0.22f, 0f);
            }

            var powers = run.GetComponent<LuffySpecialPowers>();
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol), Is.True);
            yield return WalkToAccess(body, exit, 1);
            Hit(defense, 21f);
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Guard did not start.");
            defense.ReceiveMelee(10f, MeleeKind.Punch, body.position + Vector2.right * defense.Facing);
            float health = defense.Health;
            float guard = defense.Stamina;
            var guardMeter = defense.Guard;
            var powerState = progress.GetOrCreateSpecialPowers(new SpecialPowerSettings());
            Assert.That(health, Is.LessThan(defense.MaximumHealth));
            Assert.That(guard, Is.LessThan(defense.MaximumStamina));
            Press(Key.E);
            yield return Until(() => SceneManager.GetActiveScene().path == ForwardDeck, "The exit did not load its destination.");
            Press();

            var landed = Find<PrototypeRun>();
            var landedBody = landed.GetComponent<Rigidbody2D>();
            var landedDefense = landed.GetComponent<LuffyDefense>();
            var landedPowers = landed.GetComponent<LuffySpecialPowers>();
            var spawn = landed.GetComponent<PrototypeMovementBounds>().SpawnPosition;
            Assert.That(landed.State, Is.SameAs(state));
            Assert.That(landed.Progress, Is.SameAs(progress));
            Assert.That(landed.State.Lives, Is.EqualTo(2));
            Assert.That(landedDefense.Health, Is.EqualTo(health));
            Assert.That(landedDefense.Guard, Is.SameAs(guardMeter));
            Assert.That(landedPowers.Energy, Is.EqualTo(powerState.EnergyAt(Time.timeAsDouble)).Within(0.05f));
            Assert.That(landedPowers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            Assert.That(landedPowers.Inspect(SpecialPower.Pistol).CooldownRemaining, Is.GreaterThan(0d));
            Assert.That(progress.TryGetItem(PrototypeEncounterProgress.DeckDrop, out var transferredDrop), Is.True);
            Assert.That(transferredDrop.Collected, Is.False);
            Assert.That(landedBody.position.x, Is.EqualTo(spawn.x).Within(0.05f));
            Assert.That(Object.FindObjectsByType<PrototypeRun>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<PrototypeRunHud>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<Camera>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<RunPickup>(FindObjectsSortMode.None), Is.Empty);
            var forwardExit = Find<DeckExit>();
            Assert.That(forwardExit.IsOpen, Is.False);
            Assert.That(Camera.main.WorldToViewportPoint(landedBody.position).x, Is.InRange(0f, 1f));

            Press(Key.E, Key.A);
            yield return Until(() => landedBody.position.x < spawn.x - 0.7f, "Movement did not resume in the destination.");
            Press();
            Assert.That(destinationLoads, Is.EqualTo(1));
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(ForwardDeck));
            landedBody.position = new Vector2(spawn.x + 2f, -7f);
            yield return Until(() => landedBody.position.y > -1f, "The forward deck pit did not respawn.");
            Assert.That(landedBody.position.x, Is.EqualTo(spawn.x).Within(0.05f));
            Assert.That(landedDefense.Health, Is.EqualTo(health));
            Assert.That(landed.State.Lives, Is.EqualTo(2));

            landedBody.position = (Vector2)forwardExit.transform.position + Vector2.up * 0.06f;
            yield return Until(() => Find<LuffyMotor>().IsGrounded, "Luffy did not reach the second exit.");
            Press(Key.E);
            yield return new WaitForSeconds(0.12f);
            Assert.That(cargoLoads, Is.Zero);
            Press();
            Hit(Find<PirateGunner>(), 999f);
            yield return ClearRemaining(forwardExit);
            Assert.That(progress.IsZoneComplete("prototype.forward-deck"), Is.True);
            Assert.That(landedPowers.TryCommitLaunch(SpecialPower.GatlingGun), Is.True);
            float forwardHealth = landedDefense.Health;
            float forwardEnergy = landedPowers.Energy;
            Press(Key.E);
            yield return Until(() => SceneManager.GetActiveScene().path == CargoDeck, "The second exit did not load cargo.");
            Press();

            var cargo = Find<PrototypeRun>();
            var cargoBody = cargo.GetComponent<Rigidbody2D>();
            var cargoDefense = cargo.GetComponent<LuffyDefense>();
            var cargoPowers = cargo.GetComponent<LuffySpecialPowers>();
            var cargoSpawn = cargo.GetComponent<PrototypeMovementBounds>().SpawnPosition;
            Assert.That(cargo.State, Is.SameAs(state));
            Assert.That(cargo.Progress, Is.SameAs(progress));
            Assert.That(progress.IsWaveComplete(ForwardWave), Is.True);
            Assert.That(progress.IsWaveComplete(PrototypeEncounterProgress.DeckWave), Is.True);
            Assert.That(cargoDefense.Health, Is.EqualTo(forwardHealth));
            Assert.That(cargoDefense.Guard, Is.SameAs(guardMeter));
            Assert.That(cargoPowers.Energy, Is.EqualTo(forwardEnergy).Within(0.05f));
            Assert.That(cargoPowers.Inspect(SpecialPower.GatlingGun).CooldownRemaining, Is.GreaterThan(0d));
            Assert.That(cargoPowers.NextRequiredPower, Is.EqualTo(SpecialPower.Bazooka));
            Assert.That(cargo.State.Lives, Is.EqualTo(2));
            Assert.That(cargoBody.position.x, Is.EqualTo(cargoSpawn.x).Within(0.05f));
            Assert.That(Object.FindObjectsByType<PrototypeRun>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<PrototypeRunHud>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<Camera>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<RunPickup>(FindObjectsSortMode.None), Is.Empty);
            var cargoExit = Find<DeckExit>();
            Assert.That(cargoExit.IsOpen, Is.False);
            Press(Key.E, Key.A);
            yield return Until(() => cargoBody.position.x < cargoSpawn.x - 0.7f, "Movement did not resume in cargo.");
            Press();
            cargoBody.position = new Vector2(cargoSpawn.x + 2f, -7f);
            yield return Until(() => cargoBody.position.y > -1f, "The cargo pit did not respawn.");
            Assert.That(cargoBody.position.x, Is.EqualTo(cargoSpawn.x).Within(0.05f));
            Assert.That(cargoDefense.Health, Is.EqualTo(forwardHealth));
            Assert.That(cargo.State.Lives, Is.EqualTo(2));
            cargoBody.position = (Vector2)cargoExit.transform.position + Vector2.up * 0.06f;
            yield return Until(() => Find<LuffyMotor>().IsGrounded, "Luffy did not reach the third exit.");
            Press(Key.E);
            yield return new WaitForSeconds(0.12f);
            Assert.That(aftLoads, Is.Zero);
            Press();
            Hit(Find<PirateGunner>(), 999f);
            yield return ClearRemaining(cargoExit);
            yield return WalkToAccess(cargoBody, cargoExit, -1);
            Assert.That(progress.IsZoneComplete("prototype.cargo-deck"), Is.True);
            yield return Until(() => cargoPowers.Inspect(SpecialPower.Bazooka).Ready, "Bazooka energy did not recover.");
            Assert.That(cargoPowers.TryCommitLaunch(SpecialPower.Bazooka), Is.True);
            float cargoHealth = cargoDefense.Health;
            float cargoEnergy = cargoPowers.Energy;
            Press(Key.E);
            yield return Until(() => SceneManager.GetActiveScene().path == AftDeck, "The third exit did not load aft deck.");
            Press();

            var aft = Find<PrototypeRun>();
            var aftBody = aft.GetComponent<Rigidbody2D>();
            var aftDefense = aft.GetComponent<LuffyDefense>();
            var aftPowers = aft.GetComponent<LuffySpecialPowers>();
            var aftSpawn = aft.GetComponent<PrototypeMovementBounds>().SpawnPosition;
            Assert.That(aft.State, Is.SameAs(state));
            Assert.That(aft.Progress, Is.SameAs(progress));
            Assert.That(progress.IsWaveComplete(CargoWave), Is.True);
            Assert.That(progress.IsWaveComplete(ForwardWave), Is.True);
            Assert.That(progress.IsWaveComplete(PrototypeEncounterProgress.DeckWave), Is.True);
            Assert.That(aft.State.Lives, Is.EqualTo(2));
            Assert.That(aftDefense.Health, Is.EqualTo(cargoHealth));
            Assert.That(aftDefense.Guard, Is.SameAs(guardMeter));
            Assert.That(aftPowers.Energy, Is.EqualTo(cargoEnergy).Within(0.05f));
            Assert.That(aftPowers.Inspect(SpecialPower.Bazooka).CooldownRemaining, Is.GreaterThan(0d));
            Assert.That(aftPowers.NextRequiredPower, Is.Null);
            Assert.That(aftBody.position.x, Is.EqualTo(aftSpawn.x).Within(0.05f));
            Assert.That(Object.FindObjectsByType<PrototypeRun>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<PrototypeRunHud>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<Camera>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<RunPickup>(FindObjectsSortMode.None), Is.Empty);
            var aftExit = Find<DeckExit>();
            Assert.That(aftExit.IsOpen, Is.False);
            Press(Key.E, Key.D);
            yield return Until(() => aftBody.position.x > aftSpawn.x + 0.7f, "Movement did not resume on aft deck.");
            Press();
            Assert.That(Camera.main.WorldToViewportPoint(aftBody.position).x, Is.InRange(0f, 1f));
            aftBody.position = new Vector2(aftSpawn.x + 2f, -7f);
            yield return Until(() => aftBody.position.y > -1f, "The aft pit did not respawn.");
            Assert.That(aftBody.position.x, Is.EqualTo(aftSpawn.x).Within(0.05f));
            Assert.That(aftDefense.Health, Is.EqualTo(cargoHealth));
            Assert.That(aft.State.Lives, Is.EqualTo(2));
            aftBody.position = (Vector2)aftExit.transform.position + Vector2.up * 0.06f;
            yield return Until(() => Find<LuffyMotor>().IsGrounded, "Luffy did not reach the arena exit.");
            Press(Key.E);
            yield return new WaitForSeconds(0.12f);
            Assert.That(arenaLoads, Is.Zero);
            Press();
            aftBody.position = new Vector2(20f, -0.22f);
            foreach (var pirate in Object.FindObjectsByType<EncounterPirate>(FindObjectsSortMode.None))
                Hit(pirate, 999f);
            var aftObjective = aftExit.GetComponent<DeckEnemyObjective>();
            yield return Until(() => aftObjective.DefeatedCount == 6, "The six initial pirates did not settle.");
            Assert.That(aftExit.IsOpen, Is.False);
            Assert.That(Object.FindObjectsByType<EncounterPirate>(FindObjectsSortMode.None)
                .Count(pirate => pirate.CanReceiveDamage), Is.Zero);
            yield return Until(() => Object.FindObjectsByType<EncounterPirate>(FindObjectsSortMode.None)
                .Count(pirate => pirate.CanReceiveDamage) == 8, "The second wave did not appear.");
            Assert.That(aftExit.IsOpen, Is.False);
            yield return ClearRemaining(aftExit);
            yield return WalkToAccess(aftBody, aftExit, 1);
            Assert.That(aftExit.GetComponent<DeckEnemyObjective>().DefeatedCount, Is.EqualTo(14));
            Assert.That(progress.IsZoneComplete("prototype.aft-deck"), Is.True);
            yield return Until(() => aftPowers.Inspect(SpecialPower.Pistol).Ready, "Pistol not ready before arena.");
            Assert.That(aftPowers.TryCommitLaunch(SpecialPower.Pistol), Is.True);
            float aftHealth = aftDefense.Health;
            float aftEnergy = aftPowers.Energy;
            Press(Key.E);
            yield return Until(() => SceneManager.GetActiveScene().path == Arena, "The arena did not load.");
            Press();

            var arena = Find<PrototypeRun>();
            var defenseInArena = arena.GetComponent<LuffyDefense>();
            var powersInArena = arena.GetComponent<LuffySpecialPowers>();
            var arenaBody = arena.GetComponent<Rigidbody2D>();
            var arenaSpawn = arena.GetComponent<PrototypeMovementBounds>().SpawnPosition;
            var boss = Find<AlvidaBoss>();
            Assert.That(arena.State, Is.SameAs(state));
            Assert.That(arena.Progress, Is.SameAs(progress));
            Assert.That(progress.IsWaveComplete(AftWave), Is.True);
            Assert.That(defenseInArena.Health, Is.EqualTo(aftHealth));
            Assert.That(defenseInArena.Guard, Is.SameAs(guardMeter));
            Assert.That(arena.State.Lives, Is.EqualTo(2));
            Assert.That(powersInArena.Energy, Is.EqualTo(aftEnergy).Within(0.05f));
            Assert.That(powersInArena.Inspect(SpecialPower.Pistol).CooldownRemaining, Is.GreaterThan(0d));
            Assert.That(powersInArena.NextRequiredPower, Is.Null);
            Assert.That(arenaBody.position.x, Is.EqualTo(arenaSpawn.x).Within(0.05f));
            Assert.That(boss.Health, Is.EqualTo(750f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase1));
            Assert.That(boss.GetComponent<AlvidaCombat>().Automatic, Is.True);
            Assert.That(Object.FindObjectsByType<AlvidaBoss>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<PrototypeRun>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<PrototypeRunHud>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<Camera>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<DeckExit>(FindObjectsSortMode.None), Is.Empty);
            arenaBody.position = new Vector2(3.5f, -7f);
            yield return Until(() => arenaBody.position.y > -1f, "Arena pit respawn failed.");
            Assert.That(arenaBody.position.x, Is.EqualTo(arenaSpawn.x).Within(0.05f));
            Assert.That(arena.State.Lives, Is.EqualTo(2));

            boss.ReceiveHit(new AttackHit(120f, Vector2.zero, HitReaction.Stagger, 0f, HitDelivery.Bazooka));
            Assert.That(boss.Health, Is.EqualTo(630f));
            Hit(boss, 400f);
            yield return Until(() => boss.State == AlvidaBossState.Phase2, "Alvida did not enter phase two.");
            Hit(boss, 999f);
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Vulnerable));
            Assert.That(boss.Health, Is.EqualTo(1f));
            Hit(boss, 999f);
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Vulnerable));
            Hit(defenseInArena, 999f);
            yield return Until(() => arena.State.Phase == RunPhase.Playing && !defenseInArena.IsInvulnerable,
                "Life-loss respawn failed in the arena.");
            Assert.That(arena.State.Lives, Is.EqualTo(1));
            Assert.That(defenseInArena.Health, Is.EqualTo(defenseInArena.MaximumHealth));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Vulnerable));
            Hit(defenseInArena, 999f);
            yield return Until(() => arena.State.Phase == RunPhase.GameOver, "The arena did not reach Game Over.");
            Press(Key.R);
            yield return Until(() => SceneManager.GetActiveScene().path == StartDeck, "Restart did not return to the entry deck.");
            var fresh = Find<PrototypeRun>();
            Assert.That(fresh.Progress, Is.Not.SameAs(progress));
            Assert.That(fresh.State.Lives, Is.EqualTo(3));
            Assert.That(fresh.GetComponent<LuffyDefense>().Health, Is.EqualTo(100f));
            Assert.That(fresh.GetComponent<LuffySpecialPowers>().Energy, Is.EqualTo(100f));
            Assert.That(fresh.GetComponent<LuffySpecialPowers>().NextRequiredPower, Is.EqualTo(SpecialPower.Pistol));
            Assert.That(Find<DeckExit>().IsOpen, Is.False);
            Assert.That(fresh.Progress.IsWaveComplete(ForwardWave), Is.False);
            Assert.That(fresh.Progress.IsWaveComplete(CargoWave), Is.False);
            Assert.That(fresh.Progress.IsWaveComplete(AftWave), Is.False);
            Assert.That(arenaLoads, Is.EqualTo(1));
            Assert.That(aftLoads, Is.EqualTo(1));
            Assert.That(cargoLoads, Is.EqualTo(1));
            Assert.That(destinationLoads, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator ArenaEndingWaitsForDefeatAndClearsOnRestart()
        {
            yield return SceneManager.LoadSceneAsync(Arena, LoadSceneMode.Single);
            var run = Find<PrototypeRun>();
            var boss = Find<AlvidaBoss>();
            var ending = Find<AlvidaLevelEnding>();
            var renderer = boss.GetComponent<SpriteRenderer>();
            var animator = boss.GetComponent<Animator>();
            var motor = run.GetComponent<LuffyMotor>();
            var powers = run.GetComponent<LuffySpecialPowers>();
            var bazooka = run.GetComponent<LuffyBazooka>();
            int defeats = 0;
            boss.Defeated += () => defeats++;
            yield return Until(() => motor.IsGrounded, "Luffy did not land.");
            // Preserve the miss-to-the-right and hit-to-the-left setup with the new arena entrance.
            var defender = run.GetComponent<LuffyDefense>();
            float healthAtEntry = defender.Health;
            yield return new WaitForSeconds(.60f);
            Assert.That(defender.Health, Is.EqualTo(healthAtEntry), "Alvida struck immediately after entry.");
            var playerBody = run.GetComponent<Rigidbody2D>();
            playerBody.position = new Vector2(2.8f, .91f);
            Press(Key.D);
            yield return Until(() => playerBody.linearVelocityX > 0f, "Luffy did not move along the deck.");
            while (playerBody.position.x < 4.15f)
            {
                yield return new WaitForFixedUpdate();
                Assert.That(playerBody.position.y, Is.GreaterThan(.8f), "The old gap interrupted the deck.");
                Assert.That(playerBody.linearVelocityX, Is.GreaterThan(0f), "An obstacle stopped traversal.");
            }
            Press();
            float bossX = boss.GetComponent<Rigidbody2D>().position.x;
            playerBody.position = new Vector2(bossX + 2f, .91f);
            Assert.That(boss.Health, Is.EqualTo(750f));
            Assert.That(ending.IsDialogueVisible || ending.IsComplete, Is.False);

            Hit(boss, 999f);
            Assert.That(boss.Health, Is.EqualTo(1f));
            Assert.That(ending.IsDialogueVisible || ending.IsComplete, Is.False);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol), Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun), Is.True);
            Press(Key.U);
            yield return Until(() => bazooka.Phase != BazookaPhase.Idle, "The missed Bazooka did not launch.");
            Press();
            yield return Until(() => bazooka.Phase == BazookaPhase.Idle, "The miss did not finish.");
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Vulnerable));
            Assert.That(defeats, Is.Zero);
            Assert.That(ending.IsDialogueVisible || ending.IsComplete, Is.False);

            Press(Key.A);
            yield return Until(() => motor.FacingDirection < 0, "Luffy did not turn toward Alvida.");
            Press();
            yield return Until(() => powers.Inspect(SpecialPower.Bazooka).Ready, "Bazooka did not become ready.");
            Press(Key.U);
            yield return Until(() => boss.State == AlvidaBossState.Defeated, "A valid Bazooka did not win.");
            Press();
            Assert.That(defeats, Is.EqualTo(1));
            Assert.That(ending.IsDialogueVisible || ending.IsComplete, Is.False);
            yield return Until(() => ending.IsDialogueVisible, "The dialogue did not appear.");
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, Is.GreaterThanOrEqualTo(1f));
            Assert.That(renderer.sprite.name, Is.EqualTo("Defeat_08"));
            Assert.That(run.State.Phase, Is.EqualTo(RunPhase.LevelComplete));
            Assert.That(run.TryRestart(), Is.False);
            yield return Until(() => ending.IsComplete, "The final presentation did not appear.");
            Assert.That(ending.IsDialogueVisible, Is.False);
            Assert.That(Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None), Has.Length.EqualTo(1));

            yield return Until(() => powers.Inspect(SpecialPower.Bazooka).Ready, "The post-victory cooldown did not finish.");
            Press(Key.U, Key.J, Key.K, Key.D, Key.R);
            yield return new WaitForSeconds(0.3f);
            Assert.That(bazooka.Phase, Is.EqualTo(BazookaPhase.Idle));
            Assert.That(powers.Inspect(SpecialPower.Bazooka).Ready, Is.True);
            Assert.That(defeats, Is.EqualTo(1));
            Assert.That(renderer.sprite.name, Is.EqualTo("Defeat_08"));
            Assert.That(ending.IsComplete, Is.True);
            Assert.That(run.State.Phase, Is.EqualTo(RunPhase.LevelComplete));
            Press(Key.Enter);
            yield return Until(() => run == null, "The completed level did not restart.");
            var freshEnding = Find<AlvidaLevelEnding>();
            Assert.That(freshEnding.IsDialogueVisible || freshEnding.IsComplete, Is.False);
            Assert.That(Find<AlvidaBoss>().Health, Is.EqualTo(750f));
            Assert.That(freshEnding.GetComponentInChildren<Canvas>(), Is.Null);
        }

        [UnityTest]
        public IEnumerator StoryAdvancesOnOnePressAndSurvivesRespawn()
        {
            var run = Find<PrototypeRun>();
            var story = Find<DeckStory>();
            var body = run.GetComponent<Rigidbody2D>();
            yield return Until(() => story.ActiveId == "coby-intro", "The introduction did not open.");
            Press(Key.E, Key.D);
            float startX = body.position.x;
            yield return Until(() => body.position.x > startX + 0.25f, "The introduction blocked movement.");
            Press();
            Assert.That(story.LineIndex, Is.Zero);
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(StartDeck));

            Press(Key.F);
            yield return Until(() => story.LineIndex == 1, "F did not advance to Luffy.");
            yield return new WaitForSeconds(0.3f);
            Assert.That(story.ActiveId, Is.EqualTo("coby-intro"));
            Assert.That(story.LineIndex, Is.EqualTo(1));
            Press();
            yield return null;
            Press(Key.F);
            yield return Until(() => run.Progress.IsConversationComplete("coby-intro"), "F did not close the introduction.");
            Press();
            body.position = new Vector2(startX, -7f);
            yield return Until(() => body.position.y > -1f, "The pit did not respawn.");
            Assert.That(run.Progress.IsConversationComplete("coby-intro"), Is.True);
            Assert.That(story.ActiveId, Is.Null);
            body.position = new Vector2(6.2f, -0.23f);
            yield return Until(() => story.ActiveId == "swordsmen-warning", "The deck warning did not open.");
            Assert.That(story.LineIndex, Is.Zero);
            Assert.That(story.GetComponentInChildren<Canvas>(), Is.Not.Null);
        }

        private IEnumerator WalkToAccess(Rigidbody2D body, DeckExit exit, int direction)
        {
            float accessX = exit.transform.position.x;
            body.position = new Vector2(accessX - direction * 5f, -0.22f);
            body.linearVelocity = Vector2.zero;
            yield return Until(() => Find<LuffyMotor>().IsGrounded, "Luffy did not land at the foot of the stairs.");
            Press(direction > 0 ? Key.D : Key.A);
            yield return Until(() => (body.position.x - accessX) * direction >= -0.18f, "Luffy could not walk up the stairs.");
            Press();
            yield return Until(() => Find<LuffyMotor>().IsGrounded && body.position.y > .34f,
                "Luffy did not stand on the upper landing.");
        }
        private static IEnumerator ClearRemaining(DeckExit exit)
        {
            var objective = exit.GetComponent<DeckEnemyObjective>();
            Assert.That(exit.IsOpen, Is.False);
            for (int i = 0; i < objective.RequiredCount && !exit.IsOpen; i++)
            {
                yield return Until(() => exit.IsOpen || Object.FindObjectsByType<EncounterPirate>()
                    .Any(pirate => pirate.CanReceiveDamage), "The next required group did not appear.");
                if (exit.IsOpen)
                    break;

                int before = objective.DefeatedCount;
                foreach (var pirate in Object.FindObjectsByType<EncounterPirate>().Where(pirate => pirate.CanReceiveDamage))
                    Hit(pirate, 999f);
                yield return Until(() => objective.DefeatedCount > before, "The group defeat was not registered.");
            }
            Assert.That(exit.IsOpen, Is.True);
            Assert.That(objective.DefeatedCount, Is.EqualTo(objective.RequiredCount));
        }

        private void CountDestinationLoads(Scene scene, LoadSceneMode mode)
        {
            if (scene.path == ForwardDeck)
                destinationLoads++;
            else if (scene.path == CargoDeck)
                cargoLoads++;
            else if (scene.path == AftDeck)
                aftLoads++;
            else if (scene.path == Arena)
                arenaLoads++;
        }

        private void Press(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        private static T Find<T>() where T : Object => Object.FindAnyObjectByType<T>();
        private static void Hit(DamageReceiver receiver, float damage) =>
            receiver.ReceiveHit(new AttackHit(damage, Vector2.zero, HitReaction.Stagger, 0f));

        private static IEnumerator Until(Func<bool> predicate, string message)
        {
            double deadline = Time.timeAsDouble + 9d;
            while (!predicate() && Time.timeAsDouble < deadline)
                yield return new WaitForFixedUpdate();
            Assert.That(predicate(), Is.True, message);
        }
    }
}
#endif
