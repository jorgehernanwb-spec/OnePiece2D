#if UNITY_EDITOR
using System.Collections;
using Game.Combat;
using Game.Enemies;
using Game.Player;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public sealed class SpecialPowersTests
    {
        private const string PreviewPath = "Assets/_Game/Scenes/AlvidaCombatPreview.unity";
        private AlvidaBoss boss;
        private LuffySpecialPowers powers;
        private LuffyDefense defense;
        private PrototypeRun run;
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
            yield return OpenScene();
            keyboard = InputSystem.AddDevice<Keyboard>();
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
        public IEnumerator GuardSpendsItsOwnMeterAndEnergyRecoversEvenWhileGuarding()
        {
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol), Is.True);
            Assert.That(powers.Energy, Is.EqualTo(80f));
            Assert.That(defense.Stamina, Is.EqualTo(100f));
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.LeftShift));
            yield return Until(() => defense.IsGuarding, "Luffy did not enter Shift guard.");
            var source = (Vector2)defense.transform.position + Vector2.right * defense.Facing;
            defense.ReceiveMelee(20f, MeleeKind.Punch, source);
            Assert.That(defense.LastImpact, Is.EqualTo(DefenseImpact.Blocked));
            Assert.That(defense.Stamina, Is.EqualTo(80f));
            Assert.That(powers.Energy, Is.EqualTo(80f).Within(0.01f));
            yield return Until(() => powers.Energy > 81f, "Special energy did not recover.");
            Assert.That(defense.Stamina, Is.EqualTo(80f));
        }

        [UnityTest]
        public IEnumerator PhaseChangesEncounterResetAndRespawnPreserveRunProgress()
        {
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol), Is.True);
            boss.ReceiveHit(Hit(400f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase2Transition));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            yield return Until(() => boss.State == AlvidaBossState.Phase2, "Alvida did not enter phase 2.");
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            boss.GetComponent<AlvidaCombatPreview>().RestartEncounter();
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            Assert.That(powers.Inspect(SpecialPower.Pistol).CooldownRemaining, Is.GreaterThan(0d));
            Assert.That(powers.Energy, Is.EqualTo(80f).Within(0.01f));

            Assert.That(run.State.LoseLife(), Is.True);
            defense.RestoreForReveal();
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun), Is.False);
            defense.BeginRespawnProtection(0f);
            Assert.That(run.State.FinishRespawn(), Is.True);
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun), Is.True);
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Bazooka));
        }

        [UnityTest]
        public IEnumerator NewSceneRunStartsWithFreshEnergyProgressAndCooldowns()
        {
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol), Is.True);
            RunProgress previous = run.Progress;
            yield return OpenScene();
            Assert.That(run.Progress, Is.Not.SameAs(previous));
            Assert.That(powers.Energy, Is.EqualTo(100f));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Pistol));
            Assert.That(powers.Inspect(SpecialPower.Pistol).CooldownRemaining, Is.Zero);
        }

        [UnityTest]
        public IEnumerator VulnerabilityFundsAValidSequenceAndAllowsBazookaRetryWithoutDefeatingAlvida()
        {
            boss.ReceiveHit(Hit(1000f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Vulnerable));
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka), Is.False);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol), Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun), Is.True);
            Assert.That(powers.Energy, Is.EqualTo(45f));
            Assert.That(powers.Inspect(SpecialPower.Bazooka).UsesFinisherFunding, Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka), Is.True);
            Assert.That(powers.Energy, Is.Zero);
            Assert.That(powers.NextRequiredPower, Is.Null);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka), Is.False);
            Assert.That(boss.Health, Is.EqualTo(1f));

            yield return Until(() => powers.Inspect(SpecialPower.Bazooka).CooldownRemaining == 0d,
                "Bazooka cooldown did not expire.");
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun), Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol), Is.True);
            Assert.That(powers.Inspect(SpecialPower.Bazooka).UsesFinisherFunding, Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka), Is.True);
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Vulnerable));
            Assert.That(boss.Health, Is.EqualTo(1f));

            boss.ReceiveHit(Hit(10f, HitDelivery.Bazooka));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Defeated));
            Assert.That(powers.Inspect(SpecialPower.Bazooka).UsesFinisherFunding, Is.False);
            boss.ResetEncounter();
            Assert.That(powers.NextRequiredPower, Is.Null);
            Assert.That(powers.Inspect(SpecialPower.Bazooka).UsesFinisherFunding, Is.False);
        }

        private IEnumerator OpenScene()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(PreviewPath,
                new LoadSceneParameters(LoadSceneMode.Single));
            boss = Object.FindAnyObjectByType<AlvidaBoss>();
            Assert.That(boss, Is.Not.Null);
            var combat = boss.GetComponent<AlvidaCombat>();
            combat.Automatic = false;
            defense = combat.Target;
            powers = defense.GetComponent<LuffySpecialPowers>();
            run = defense.GetComponent<PrototypeRun>();
            Assert.That(powers, Is.Not.Null);
            Assert.That(run, Is.Not.Null);
        }

        private static AttackHit Hit(float damage, HitDelivery delivery = HitDelivery.Standard) =>
            new(damage, Vector2.zero, HitReaction.Stagger, 0f, delivery);

        private static IEnumerator Until(System.Func<bool> condition, string message)
        {
            double deadline = Time.timeAsDouble + 9d;
            while (!condition() && Time.timeAsDouble < deadline)
                yield return new WaitForFixedUpdate();
            Assert.That(condition(), Is.True, message);
        }
    }
}
#endif
