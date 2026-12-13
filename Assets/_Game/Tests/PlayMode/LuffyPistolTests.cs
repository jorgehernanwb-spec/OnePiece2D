#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using Game.Combat;
using Game.Enemies;
using Game.Npc;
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
    public sealed class LuffyPistolTests
    {
        private LuffyPistol pistol;
        private LuffyCombat combat;
        private LuffySpecialPowers powers;
        private LuffyMotor motor;
        private LuffyDefense defense;
        private Rigidbody2D body;
        private AttackHitbox hitbox;
        private LuffyPistolPresentation presentation;
        private AlvidaBoss boss;
        private TrainingTarget target;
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
                "Assets/_Game/Scenes/PistolCombatPreview.unity", new LoadSceneParameters(LoadSceneMode.Single));
            keyboard = InputSystem.AddDevice<Keyboard>();
            pistol = Object.FindAnyObjectByType<LuffyPistol>();
            boss = Object.FindAnyObjectByType<AlvidaBoss>();
            target = Object.FindAnyObjectByType<TrainingTarget>();
            Assert.That(pistol, Is.Not.Null);
            Assert.That(boss, Is.Not.Null);
            Assert.That(target, Is.Not.Null);
            combat = pistol.GetComponent<LuffyCombat>();
            powers = pistol.GetComponent<LuffySpecialPowers>();
            motor = pistol.GetComponent<LuffyMotor>();
            defense = pistol.GetComponent<LuffyDefense>();
            body = pistol.GetComponent<Rigidbody2D>();
            hitbox = pistol.GetComponent<AttackHitbox>();
            presentation = pistol.GetComponent<LuffyPistolPresentation>();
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
        public IEnumerator KeyboardLaunchCommitsOnceAndRunsEveryPhase()
        {
            var phases = new List<PistolPhase>();
            pistol.PhaseChanged += phases.Add;
            Press(Key.L);
            yield return Until(() => pistol.Phase == PistolPhase.Preparation, "Pistol did not start.");
            Assert.That(powers.Energy, Is.EqualTo(80f));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            Assert.That(powers.Inspect(SpecialPower.Pistol).CooldownRemaining, Is.GreaterThan(1.8d));
            Assert.That(target.HitCount, Is.Zero);
            Assert.That(hitbox.IsActive, Is.False);
            Assert.That(presentation.Exposure, Is.EqualTo(1));
            Assert.That(presentation.HasExtendedLayers, Is.False);

            yield return Until(() => pistol.Phase == PistolPhase.Extension, "Pistol did not extend.");
            Assert.That(target.HitCount, Is.Zero);
            yield return Until(() => pistol.Phase == PistolPhase.Impact, "Pistol did not impact.");
            Assert.That(hitbox.IsActive, Is.True);
            Assert.That(target.HitCount, Is.EqualTo(1));
            AssertImpactLayers(false);
            yield return Until(() => pistol.Phase == PistolPhase.Retraction, "Pistol did not retract.");
            Assert.That(hitbox.IsActive, Is.False);
            yield return Until(() => pistol.Phase == PistolPhase.Idle, "Pistol did not recover.");
            Assert.That(combat.IsAttacking, Is.False);
            Assert.That(presentation.Exposure, Is.Zero);
            Assert.That(presentation.HasExtendedLayers, Is.False);
            Assert.That(powers.Energy, Is.EqualTo(80f));
            Assert.That(phases, Is.EqualTo(new[] { PistolPhase.Preparation, PistolPhase.Extension, PistolPhase.Impact,
                PistolPhase.Retraction, PistolPhase.Recovery, PistolPhase.Idle }));

            yield return Until(() => powers.Inspect(SpecialPower.Pistol).CooldownRemaining == 0d,
                "Pistol cooldown did not expire.");
            Press();
            yield return null;
            Press(Key.L);
            yield return new WaitForSeconds(0.25f);
            Assert.That(pistol.Phase, Is.EqualTo(PistolPhase.Idle));
            Assert.That(target.HitCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator SweptHitboxHitsEachFrontTargetOnceAndIgnoresBehindOutOfReachAndCoby()
        {
            var extra = target.gameObject.AddComponent<BoxCollider2D>();
            extra.size = target.GetComponent<BoxCollider2D>().size;
            extra.isTrigger = true;
            var second = CloneTarget(1.4f);
            var tooFar = CloneTarget(3.75f);
            var behind = CloneTarget(-0.65f);
            var misleading = behind.gameObject.AddComponent<BoxCollider2D>();
            misleading.offset = new Vector2(2f, 0f);
            misleading.isTrigger = true;
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            Assert.That(coby, Is.Not.Null);
            coby.enabled = false;
            var cobyBody = coby.GetComponent<Rigidbody2D>();
            cobyBody.position = new Vector2(1.9f, 0.95f);
            var observerCollider = coby.gameObject.AddComponent<BoxCollider2D>();
            observerCollider.isTrigger = true;
            Physics2D.SyncTransforms();

            Press(Key.L);
            yield return Until(() => pistol.Phase == PistolPhase.Recovery, "Pistol did not recover.");
            Assert.That(target.HitCount, Is.EqualTo(1));
            Assert.That(target.Health, Is.EqualTo(78f));
            Assert.That(second.HitCount, Is.EqualTo(1));
            Assert.That(second.Health, Is.EqualTo(78f));
            Assert.That(behind.HitCount, Is.Zero);
            Assert.That(tooFar.HitCount, Is.Zero);
            Assert.That(boss.Health, Is.EqualTo(750f));
            Assert.That(coby.GetComponent<DamageReceiver>(), Is.Null);
            Assert.That(cobyBody.position.x, Is.EqualTo(1.9f).Within(0.01f));
            Assert.That(Object.FindObjectsByType<CombatProjectile>(FindObjectsSortMode.None), Is.Empty);
        }

        [UnityTest]
        public IEnumerator LeftFacingPistolHitsAlvidaAndMovementResumesAfterRecovery()
        {
            Press(Key.LeftArrow);
            yield return Until(() => motor.FacingDirection == -1, "Luffy did not turn left.");
            Press(Key.L);
            yield return Until(() => pistol.Phase == PistolPhase.Preparation, "Pistol did not start.");
            Vector2 start = body.position;
            Press(Key.RightArrow, Key.UpArrow, Key.J, Key.K);
            yield return Until(() => pistol.Phase == PistolPhase.Impact, "Pistol did not impact.");
            Assert.That(pistol.Facing, Is.EqualTo(-1));
            AssertImpactLayers(true);
            Assert.That(pistol.ImpactArea.xMax, Is.LessThan(body.position.x));
            Assert.That(body.position.x, Is.EqualTo(start.x).Within(0.09f));
            Assert.That(motor.IsGrounded, Is.True);
            Assert.That(boss.Health, Is.EqualTo(700f));
            Assert.That(target.HitCount, Is.Zero);
            yield return Until(() => pistol.Phase == PistolPhase.Idle, "Pistol did not recover.");
            yield return Until(() => motor.FacingDirection == 1 && body.linearVelocityX > 0f,
                "Luffy did not resume movement.");
            Assert.That(combat.IsAttacking, Is.False);
            Assert.That(motor.IsGrounded, Is.True);
        }

        [UnityTest]
        public IEnumerator GuardCrouchAndBasicAttacksRejectPistolWithoutSpending()
        {
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Luffy did not guard.");
            Press(Key.LeftShift, Key.L);
            yield return new WaitForSeconds(0.08f);
            AssertRejected();

            Press(Key.DownArrow);
            yield return Until(() => motor.IsCrouching, "Luffy did not crouch.");
            Press(Key.DownArrow, Key.L);
            yield return new WaitForSeconds(0.08f);
            AssertRejected();

            Press();
            yield return Until(() => !motor.IsCrouching, "Luffy did not stand.");
            Press(Key.J);
            yield return Until(() => combat.IsAttacking, "The J punch did not start.");
            Press(Key.L);
            yield return new WaitForSeconds(0.28f);
            AssertRejected();

            AttackKind? kind = null;
            combat.AttackStarted += (value, _) => kind = value;
            Press(Key.K);
            yield return Until(() => kind != null, "The K kick did not start.");
            Assert.That(kind, Is.EqualTo(AttackKind.Kick));
            AssertRejected();
        }

        [UnityTest]
        public IEnumerator RespawnCancelsImpactAndReleasesControlWithoutRefundingARealLaunch()
        {
            Press(Key.L);
            yield return Until(() => pistol.Phase == PistolPhase.Preparation, "Pistol did not start.");
            pistol.GetComponent<PrototypeMovementBounds>().RespawnAtStart();
            Assert.That(pistol.Phase, Is.EqualTo(PistolPhase.Idle));
            Assert.That(combat.IsAttacking, Is.False);
            Assert.That(hitbox.IsActive, Is.False);
            Assert.That(powers.Energy, Is.EqualTo(80f));
            yield return new WaitForSeconds(0.55f);
            Assert.That(target.HitCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator PresentationTracksRetractionAndReturnsToCombatIdle()
        {
            Press(Key.L);
            yield return Until(() => pistol.Phase == PistolPhase.Extension, "Pistol did not extend.");
            var fist = pistol.transform.Find("Pistol Fist").GetComponent<SpriteRenderer>();
            float near = fist.transform.localPosition.x;
            Assert.That(presentation.HasExtendedLayers, Is.True);
            Assert.That(hitbox.IsActive, Is.False);
            yield return Until(() => pistol.Phase == PistolPhase.Impact, "Pistol did not impact.");
            Assert.That(fist.transform.localPosition.x, Is.GreaterThan(near));
            yield return Until(() => presentation.Exposure == 8, "Pistol did not retract.");
            Assert.That(fist.transform.localPosition.x, Is.LessThan(3.2f));
            Assert.That(hitbox.IsActive, Is.False);
            yield return Until(() => presentation.Exposure == 9, "Recovery body was not presented.");
            Assert.That(presentation.HasExtendedLayers, Is.False);
            yield return Until(() => pistol.Phase == PistolPhase.Idle, "Pistol did not recover.");
            var animator = pistol.GetComponent<Animator>();
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("CombatIdle"),
                "Combat Idle did not resume.");
            Assert.That(pistol.transform.Find("Visual").GetComponent<SpriteRenderer>().forceRenderingOff, Is.False);
            Assert.That(target.HitCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator DisablingDuringExtensionClearsEveryLayer()
        {
            Press(Key.L);
            yield return Until(() => pistol.Phase == PistolPhase.Extension, "Pistol did not extend.");
            Assert.That(presentation.HasExtendedLayers, Is.True);
            pistol.enabled = false;
            Assert.That(presentation.Exposure, Is.Zero);
            Assert.That(presentation.HasExtendedLayers, Is.False);
            Assert.That(pistol.transform.Find("Pistol Body").GetComponent<SpriteRenderer>().enabled, Is.False);
            Assert.That(pistol.transform.Find("Visual").GetComponent<SpriteRenderer>().forceRenderingOff, Is.False);
            yield return new WaitForSeconds(0.25f);
            Assert.That(target.HitCount, Is.Zero);
        }

        private void AssertImpactLayers(bool flip)
        {
            Assert.That(presentation.Exposure, Is.InRange(5, 6));
            Assert.That(presentation.HasExtendedLayers, Is.True);
            foreach (string layer in new[] { "Pistol Body", "Pistol Arm", "Pistol Fist" })
                Assert.That(pistol.transform.Find(layer).GetComponent<SpriteRenderer>().flipX, Is.EqualTo(flip));
            var fist = pistol.transform.Find("Pistol Fist");
            Assert.That(fist.localPosition.x, Is.EqualTo(pistol.Fist.x - pistol.Shoulder.x).Within(0.001f));
            Assert.That(fist.localPosition.y, Is.EqualTo(pistol.Fist.y - body.position.y).Within(0.001f));
        }

        private void AssertRejected()
        {
            Assert.That(pistol.Phase, Is.EqualTo(PistolPhase.Idle));
            Assert.That(presentation.Exposure, Is.Zero);
            Assert.That(powers.Energy, Is.EqualTo(100f));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Pistol));
        }

        private TrainingTarget CloneTarget(float x)
        {
            var position = new Vector3(x, target.transform.position.y, 0f);
            return Object.Instantiate(target.gameObject, position, Quaternion.identity).GetComponent<TrainingTarget>();
        }

        private void Press(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        private static IEnumerator Until(System.Func<bool> condition, string message)
        {
            double deadline = Time.timeAsDouble + 4d;
            while (!condition() && Time.timeAsDouble < deadline)
                yield return new WaitForFixedUpdate();
            Assert.That(condition(), Is.True, message);
        }
    }
}
#endif
