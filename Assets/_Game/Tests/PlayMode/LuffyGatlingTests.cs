#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using Game.Combat;
using Game.Enemies;
using Game.Npc;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public sealed class LuffyGatlingTests
    {
        private LuffyGatlingGun gatling;
        private LuffyGatlingPresentation presentation;
        private LuffyPistol pistol;
        private LuffySpecialPowers powers;
        private LuffyCombat combat;
        private LuffyDefense defense;
        private LuffyMotor motor;
        private Rigidbody2D body;
        private AttackHitbox hitbox;
        private TrainingTarget target;
        private AlvidaBoss boss;
        private Keyboard keyboard;
        private bool previousRunInBackground;
        private InputSettings.BackgroundBehavior previousFocus;
        private InputSettings.EditorInputBehaviorInPlayMode previousRouting;

        [UnitySetUp]
        public IEnumerator LoadPreview()
        {
            previousRunInBackground = Application.runInBackground;
            previousFocus = InputSystem.settings.backgroundBehavior;
            previousRouting = InputSystem.settings.editorInputBehaviorInPlayMode;
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/_Game/Scenes/GatlingCombatPreview.unity", new LoadSceneParameters(LoadSceneMode.Single));
            keyboard = InputSystem.AddDevice<Keyboard>();
            gatling = Object.FindAnyObjectByType<LuffyGatlingGun>();
            Assert.That(gatling, Is.Not.Null);
            presentation = gatling.GetComponent<LuffyGatlingPresentation>();
            Assert.That(presentation, Is.Not.Null);
            pistol = gatling.GetComponent<LuffyPistol>();
            powers = gatling.GetComponent<LuffySpecialPowers>();
            combat = gatling.GetComponent<LuffyCombat>();
            defense = gatling.GetComponent<LuffyDefense>();
            motor = gatling.GetComponent<LuffyMotor>();
            body = gatling.GetComponent<Rigidbody2D>();
            hitbox = gatling.GetComponent<AttackHitbox>();
            target = Object.FindAnyObjectByType<TrainingTarget>();
            boss = Object.FindAnyObjectByType<AlvidaBoss>();
            yield return Until(() => motor.IsGrounded, "Luffy did not land.");
        }

        [UnityTearDown]
        public IEnumerator RestoreInput()
        {
            if (keyboard != null)
                InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = previousFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = previousRouting;
            Application.runInBackground = previousRunInBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator RequiresRealPistolAndCommitsEnergyAndCooldownOnce()
        {
            Press(Key.I);
            yield return new WaitForSeconds(0.08f);
            Assert.That(gatling.Phase, Is.EqualTo(GatlingPhase.Idle));
            Assert.That(presentation.Exposure, Is.Zero);
            Assert.That(powers.Energy, Is.EqualTo(100f));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Pistol));

            Press(Key.L);
            yield return Until(() => pistol.Phase == PistolPhase.Preparation, "Pistol did not start.");
            Press(Key.I);
            yield return new WaitForSeconds(0.08f);
            Assert.That(gatling.Phase, Is.EqualTo(GatlingPhase.Idle));
            Assert.That(presentation.Exposure, Is.Zero);
            Assert.That(powers.Energy, Is.EqualTo(80f));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            yield return Until(() => pistol.Phase == PistolPhase.Idle, "Pistol did not finish.");

            Press();
            yield return null;
            Press(Key.I);
            yield return Until(() => gatling.Phase == GatlingPhase.Preparation, "Gatling did not start.");
            Assert.That(powers.Energy, Is.EqualTo(45f));
            Assert.That(presentation.Exposure, Is.EqualTo(1));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Bazooka));
            Assert.That(powers.Inspect(SpecialPower.GatlingGun).CooldownRemaining, Is.InRange(3.8d, 4d));
            yield return Until(() => gatling.Phase == GatlingPhase.Idle, "Gatling did not finish.");
            Assert.That(powers.Energy, Is.EqualTo(45f).Within(0.1f));
            Assert.That(powers.Inspect(SpecialPower.GatlingGun).CooldownRemaining, Is.GreaterThan(2.5d));
            Assert.That(target.Health, Is.EqualTo(38f));
            yield return Until(() => powers.Inspect(SpecialPower.GatlingGun).CooldownRemaining == 0d,
                "Gatling cooldown did not expire.");
            Press();
            yield return null;
            Press(Key.I);
            yield return new WaitForSeconds(0.08f);
            Assert.That(gatling.Phase, Is.EqualTo(GatlingPhase.Idle));
            Assert.That(target.HitCount, Is.EqualTo(9));
        }

        [UnityTest]
        public IEnumerator EightWindowsDeduplicateCollidersAndRespectRangeDirectionAndCoby()
        {
            yield return UnlockGatling();
            var extra = target.gameObject.AddComponent<BoxCollider2D>();
            extra.size = target.GetComponent<BoxCollider2D>().size;
            extra.isTrigger = true;
            var outside = CloneTarget(2.35f);
            var rear = CloneTarget(-0.7f);
            var forwardCollider = rear.gameObject.AddComponent<BoxCollider2D>();
            forwardCollider.offset = Vector2.right * 1.9f;
            forwardCollider.isTrigger = true;
            var unavailable = CloneTarget(1.15f);
            unavailable.enabled = false;

            var coby = Object.FindAnyObjectByType<CobyObserver>();
            Assert.That(coby, Is.Not.Null);
            coby.enabled = false;
            var cobyBody = coby.GetComponent<Rigidbody2D>();
            cobyBody.position = new Vector2(1.2f, 0.95f);
            coby.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
            Physics2D.SyncTransforms();

            var strikes = new List<int>();
            var arms = new List<GatlingArm>();
            gatling.PhaseChanged += phase =>
            {
                if (phase == GatlingPhase.Impact)
                {
                    strikes.Add(gatling.Punch);
                    arms.Add(gatling.Arm);
                }
            };
            Press(Key.I);
            yield return Until(() => gatling.Phase == GatlingPhase.Recovery, "Gatling did not reach recovery.");
            Assert.That(strikes, Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }));
            Assert.That(arms, Is.EqualTo(new[] { GatlingArm.Left, GatlingArm.Right, GatlingArm.Left,
                GatlingArm.Right, GatlingArm.Left, GatlingArm.Right, GatlingArm.Left, GatlingArm.Right }));
            Assert.That(target.HitCount, Is.EqualTo(9));
            Assert.That(target.Health, Is.EqualTo(38f));
            Assert.That(outside.HitCount, Is.Zero);
            Assert.That(rear.HitCount, Is.Zero);
            Assert.That(unavailable.HitCount, Is.Zero);
            Assert.That(boss.Health, Is.EqualTo(750f));
            Assert.That(coby.GetComponent<DamageReceiver>(), Is.Null);
            Assert.That(cobyBody.position.x, Is.EqualTo(1.2f).Within(0.01f));
            Assert.That(hitbox.IsActive, Is.False);
        }

        [UnityTest]
        public IEnumerator GatlingFacesLeftDamagesAlvidaAndSurvivesNonlethalDamage()
        {
            Press(Key.LeftArrow);
            yield return Until(() => motor.FacingDirection == -1, "Luffy did not turn left.");
            yield return UnlockGatling();
            float before = boss.Health;
            Press(Key.I);
            yield return Until(() => gatling.Phase == GatlingPhase.Impact, "Gatling did not impact.");
            Vector2 start = body.position;
            Press(Key.RightArrow, Key.J, Key.K, Key.LeftShift);
            defense.ReceiveMelee(8f, MeleeKind.Sword, body.position + Vector2.left);
            Assert.That(defense.Health, Is.EqualTo(92f));
            Assert.That(gatling.Facing, Is.EqualTo(-1));
            Assert.That(gatling.ImpactArea.xMax, Is.LessThan(body.position.x));
            yield return Until(() => gatling.Phase == GatlingPhase.Recovery, "Nonlethal damage stopped Gatling.");
            Assert.That(body.position.x, Is.EqualTo(start.x).Within(0.09f));
            Assert.That(boss.Health, Is.EqualTo(before - 80f));
            Assert.That(target.HitCount, Is.Zero);
            yield return Until(() => gatling.Phase == GatlingPhase.Idle, "Gatling did not recover.");
            yield return Until(() => motor.FacingDirection == 1 && body.linearVelocityX > 0f, "Movement stayed locked.");
            Assert.That(defense.IsGuarding, Is.True);
            Assert.That(combat.IsAttacking, Is.False);
        }

        [UnityTest]
        public IEnumerator GuardAndBasicAttacksRejectGatlingAndDefeatCancelsTheBurst()
        {
            yield return UnlockGatling();
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Guard did not start.");
            Press(Key.LeftShift, Key.I);
            yield return new WaitForSeconds(0.08f);
            AssertRejected();

            Press(Key.J);
            yield return Until(() => combat.IsAttacking, "J did not start.");
            Press(Key.I);
            yield return Until(() => !combat.IsAttacking, "J did not finish.");
            AssertRejected();

            Press(Key.K);
            yield return Until(() => combat.IsAttacking, "K did not start.");
            Press(Key.I);
            yield return Until(() => !combat.IsAttacking, "K did not finish.");
            AssertRejected();

            Press();
            yield return null;
            Press(Key.I);
            yield return Until(() => gatling.Phase == GatlingPhase.Impact, "Gatling did not impact.");
            int totalHits = target.HitCount;
            Assert.That(hitbox.IsActive, Is.True);
            defense.ReceiveMelee(110f, MeleeKind.Sword, body.position + Vector2.right);
            Assert.That(gatling.Phase, Is.EqualTo(GatlingPhase.Idle));
            Assert.That(hitbox.IsActive, Is.False);
            Assert.That(combat.IsAttacking, Is.False);
            AssertLayersCleared();
            yield return new WaitForSeconds(0.35f);
            Assert.That(target.HitCount, Is.EqualTo(totalHits));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Bazooka));
        }

        [UnityTest]
        public IEnumerator PresentationUsesEveryExposureAndEveryImpactDealsFiveToAlvida()
        {
            Press(Key.LeftArrow);
            yield return Until(() => motor.FacingDirection == -1, "Luffy did not turn left.");
            yield return UnlockGatling();
            float initialHealth = boss.Health;
            double accepted = 0d;
            var exposures = new List<int>();
            bool sawRelay = false;
            gatling.PhaseChanged += ObservePhase;

            Press(Key.I);
            yield return Until(() => presentation.Exposure == 19, "The final recovery pose was not presented.");
            exposures.Add(presentation.Exposure);
            Assert.That(exposures, Is.EqualTo(System.Linq.Enumerable.Range(1, 19)));
            Assert.That(sawRelay, Is.True);
            Assert.That(boss.Health, Is.EqualTo(initialHealth - 80f));
            yield return Until(() => gatling.Phase == GatlingPhase.Idle, "Gatling did not recover.");
            AssertLayersCleared();
            var animator = gatling.GetComponent<Animator>();
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("CombatIdle"),
                "Luffy did not return to CombatIdle.");

            void ObservePhase(GatlingPhase phase)
            {
                if (phase == GatlingPhase.Idle)
                    return;
                exposures.Add(presentation.Exposure);
                if (phase == GatlingPhase.Preparation)
                {
                    accepted = Time.fixedTimeAsDouble;
                    Assert.That(Renderer("Body").flipX, Is.True);
                    Assert.That(Visual().forceRenderingOff, Is.True);
                    return;
                }

                int index = gatling.Punch - 1;
                double time = Time.fixedTimeAsDouble - accepted;
                if (phase == GatlingPhase.Recovery)
                {
                    Assert.That(time, Is.EqualTo(0.96d).Within(0.001d));
                    Assert.That(hitbox.IsActive, Is.False);
                    return;
                }

                string side = index % 2 == 0 ? "Left" : "Right";
                string other = index % 2 == 0 ? "Right" : "Left";
                Assert.That(gatling.Arm.ToString(), Is.EqualTo(side));
                var arm = Renderer(side + " Arm");
                var fist = Renderer(side + " Fist");
                Assert.That(arm.enabled && fist.enabled && arm.flipX && fist.flipX, Is.True);
                Assert.That(arm.sortingOrder, Is.GreaterThan(Renderer("Body").sortingOrder));
                Assert.That(fist.sortingOrder, Is.GreaterThan(arm.sortingOrder));

                if (phase == GatlingPhase.Windup)
                {
                    Assert.That(time, Is.EqualTo(0.16d + index * 0.10d).Within(0.001d));
                    Assert.That(hitbox.IsActive, Is.False);
                    Assert.That(boss.Health, Is.EqualTo(initialHealth - 10f * index));
                    if (index > 0)
                    {
                        var previousArm = Renderer(other + " Arm");
                        var previousFist = Renderer(other + " Fist");
                        Assert.That(previousArm.enabled && previousArm.flipX, Is.True);
                        Assert.That(previousArm.sortingOrder, Is.LessThan(Renderer("Body").sortingOrder));
                        Assert.That(previousFist.enabled, Is.False);
                        sawRelay = true;
                    }
                    return;
                }

                Assert.That(time, Is.EqualTo(0.22d + index * 0.10d).Within(0.001d));
                // PhaseChanged precedes SampleArea in the same physics tick.
                Assert.That(hitbox.IsActive, Is.False);
                Assert.That(Renderer(other + " Arm").enabled, Is.False);
                Assert.That(Renderer(other + " Fist").enabled, Is.False);
                Assert.That(fist.transform.localPosition.x, Is.EqualTo(-1.85f).Within(0.001f));
                Assert.That(fist.transform.localPosition.y, Is.EqualTo(index % 2 == 0 ? 0.20f : 0.04f).Within(0.001f));
            }
        }

        [UnityTest]
        public IEnumerator CooldownAndEnergyRejectVisualsAndDisablingClearsBothPairs()
        {
            yield return UnlockGatling();
            // Set up availability with the existing power ledger; no attack has been accepted yet.
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun), Is.True);
            Press(Key.I);
            yield return new WaitForSeconds(0.08f);
            Assert.That(powers.Inspect(SpecialPower.GatlingGun).CooldownRemaining, Is.GreaterThan(0d));
            Assert.That(presentation.Exposure, Is.Zero);
            yield return Until(() => powers.Inspect(SpecialPower.GatlingGun).CooldownRemaining == 0d,
                "Gatling cooldown did not expire.");
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka), Is.True);
            Assert.That(powers.Inspect(SpecialPower.GatlingGun).EnergyShortfall, Is.GreaterThan(0f));
            Press();
            yield return null;
            Press(Key.I);
            yield return new WaitForSeconds(0.08f);
            Assert.That(powers.Inspect(SpecialPower.GatlingGun).Unlocked, Is.True);
            Assert.That(presentation.Exposure, Is.Zero);
            yield return Until(() => powers.Inspect(SpecialPower.GatlingGun).Ready, "Energy did not recover.");
            Press();
            yield return null;
            Press(Key.I);
            yield return Until(() => gatling.Phase == GatlingPhase.Windup && gatling.Punch == 2,
                "Gatling did not reach the first relay.");
            Assert.That(Renderer("Left Arm").enabled && Renderer("Right Arm").enabled, Is.True);
            Assert.That(Renderer("Left Fist").flipX || Renderer("Right Fist").flipX, Is.False);
            gatling.enabled = false;
            AssertLayersCleared();
        }

        private SpriteRenderer Renderer(string layer) =>
            gatling.transform.Find("Gatling " + layer).GetComponent<SpriteRenderer>();

        private SpriteRenderer Visual() => gatling.transform.Find("Visual").GetComponent<SpriteRenderer>();

        private void AssertLayersCleared()
        {
            Assert.That(presentation.Exposure, Is.Zero);
            Assert.That(Visual().forceRenderingOff, Is.False);
            foreach (string layer in new[] { "Body", "Left Arm", "Left Fist", "Right Arm", "Right Fist" })
                Assert.That(Renderer(layer).enabled, Is.False, layer);
        }

        [UnityTest]
        public IEnumerator PistolDefeatsFullHealthPiratesOnDirectImpact() => HitFullHealthPirates(Key.L);

        [UnityTest]
        public IEnumerator GatlingDefeatsFullHealthPiratesWithinEightPunches() => HitFullHealthPirates(Key.I);

        [UnityTest]
        public IEnumerator BazookaDefeatsMultipleFullHealthPiratesInOneArea() => HitFullHealthPirates(Key.U);

        private IEnumerator HitFullHealthPirates(Key key)
        {
            LuffyBazooka bazooka = null;
            if (key != Key.L)
                Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol), Is.True);
            if (key == Key.U)
            {
                // The Gatling preview predates Bazooka. Mount the same gameplay component used in the campaign.
                bazooka = body.gameObject.AddComponent<LuffyBazooka>();
                Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun), Is.True);
                yield return Until(() => powers.Inspect(SpecialPower.Bazooka).Ready, "Bazooka did not charge.");
            }

            var sword = SpawnPirate("PirateSwordsman", 1.42f, 85f);
            var brawler = SpawnPirate("PirateBrawler", 1.60f, 320f);
            var gunner = SpawnPirate("PirateGunner", 1.74f, 100f);
            var outside = SpawnPirate("PirateSwordsman", -0.8f, 85f);

            Press(key);
            if (bazooka != null)
                yield return Until(() => bazooka.Phase != BazookaPhase.Idle, "Bazooka did not launch.");
            yield return Until(() => brawler.Health < 320f, "The special did not reach the brawler.");
            if (key == Key.I)
            {
                Assert.That(gatling.PunchCount, Is.EqualTo(8));
                Assert.That(brawler.Health, Is.EqualTo(280f));
                yield return Until(() => gatling.Phase == GatlingPhase.Idle, "Gatling did not finish.");
            }

            Assert.That(sword.Health, Is.Zero);
            Assert.That(brawler.Health, Is.Zero);
            Assert.That(gunner.Health, Is.Zero);
            Assert.That(outside.Health, Is.EqualTo(85f));
        }

        private EncounterPirate SpawnPirate(string prefabName, float offset, float maximumHealth)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Game/Prefabs/{prefabName}.prefab");
            var position = body.position + Vector2.right * offset;
            var pirate = Object.Instantiate(prefab, position, Quaternion.identity).GetComponent<EncounterPirate>();
            var hull = pirate.GetComponent<BoxCollider2D>();
            pirate.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            foreach (var other in Object.FindObjectsByType<EncounterPirate>())
                if (other != pirate)
                    Physics2D.IgnoreCollision(hull, other.GetComponent<BoxCollider2D>());
            Physics2D.IgnoreCollision(hull, body.GetComponent<BoxCollider2D>());
            Assert.That(pirate.Health, Is.EqualTo(maximumHealth));
            return pirate;
        }

        private IEnumerator UnlockGatling()
        {
            Press(Key.L);
            yield return Until(() => pistol.Phase == PistolPhase.Preparation, "Pistol did not start.");
            yield return Until(() => pistol.Phase == PistolPhase.Idle, "Pistol did not finish.");
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
        }

        private void AssertRejected()
        {
            Assert.That(gatling.Phase, Is.EqualTo(GatlingPhase.Idle));
            Assert.That(presentation.Exposure, Is.Zero);
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            Assert.That(powers.Inspect(SpecialPower.GatlingGun).CooldownRemaining, Is.Zero);
            Assert.That(powers.Energy, Is.GreaterThanOrEqualTo(80f));
        }

        [UnityTest]
        public IEnumerator EncounterResetClearsTheBurstAndSceneReloadHasNoOldLayers()
        {
            yield return UnlockGatling();
            Press(Key.I);
            yield return Until(() => gatling.Phase == GatlingPhase.Windup && gatling.Punch == 2,
                "Gatling did not reach the first relay.");
            boss.GetComponent<AlvidaCombatPreview>().RestartEncounter();
            Assert.That(gatling.Phase, Is.EqualTo(GatlingPhase.Idle));
            AssertLayersCleared();
            var oldBody = Renderer("Body");

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/_Game/Scenes/GatlingCombatPreview.unity", new LoadSceneParameters(LoadSceneMode.Single));
            Assert.That(oldBody == null, Is.True);
            var fresh = Object.FindAnyObjectByType<LuffyGatlingPresentation>();
            Assert.That(fresh.Exposure, Is.Zero);
            Assert.That(fresh.transform.Find("Gatling Body"), Is.Null);
        }

        private TrainingTarget CloneTarget(float x) =>
            Object.Instantiate(target.gameObject, new Vector3(x, target.transform.position.y, 0f),
                Quaternion.identity).GetComponent<TrainingTarget>();

        private void Press(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        private static IEnumerator Until(System.Func<bool> condition, string message)
        {
            double deadline = Time.timeAsDouble + 5d;
            while (!condition() && Time.timeAsDouble < deadline)
                yield return new WaitForFixedUpdate();
            Assert.That(condition(), Is.True, message);
        }
    }
}
#endif
