#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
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
    public sealed class AlvidaBossTests
    {
        private AlvidaBoss boss;
        private AlvidaCombat combat;
        private LuffyDefense luffy;
        private Rigidbody2D luffyBody;
        private Rigidbody2D alvidaBody;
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
                "Assets/_Game/Scenes/AlvidaCombatPreview.unity", new LoadSceneParameters(LoadSceneMode.Single));
            keyboard = InputSystem.AddDevice<Keyboard>();
            boss = Object.FindAnyObjectByType<AlvidaBoss>();
            Assert.That(boss, Is.Not.Null);
            combat = boss.GetComponent<AlvidaCombat>();
            combat.Automatic = false;
            luffy = combat.Target;
            luffyBody = luffy.GetComponent<Rigidbody2D>();
            alvidaBody = boss.GetComponent<Rigidbody2D>();
            var motor = boss.GetComponent<AlvidaMotor>();
            yield return Until(() => motor.Supported
                && Mathf.Abs(luffyBody.position.x - alvidaBody.position.x - 1.8f) < 0.02f);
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
        public IEnumerator RealLuffyPunchDealsDamageOnceAcrossMultipleCollidersAndFrames()
        {
            var hull = boss.GetComponent<BoxCollider2D>();
            var extraHull = boss.gameObject.AddComponent<BoxCollider2D>();
            extraHull.isTrigger = true;
            extraHull.offset = hull.offset;
            extraHull.size = hull.size;
            var playerMotor = luffy.GetComponent<LuffyMotor>();
            yield return Until(() => playerMotor.IsGrounded);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.LeftArrow));
            yield return Until(() => luffyBody.position.x - alvidaBody.position.x <= 1.1f,
                "Luffy did not approach Alvida.");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return Until(() => playerMotor.IsGrounded && Mathf.Abs(luffyBody.linearVelocityX) < 0.01f,
                "Luffy did not stop on the deck.");
            Assert.That(playerMotor.FacingDirection, Is.EqualTo(-1));
            var playerCombat = luffy.GetComponent<LuffyCombat>();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.J));
            yield return Until(() => playerCombat.IsAttacking, "Luffy did not start the punch.");
            yield return Until(() => boss.Health < 750f, "The punch did not reach Alvida.");
            yield return new WaitForSeconds(0.35f);
            Assert.That(boss.Health, Is.EqualTo(742f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase1));
        }

        [UnityTest]
        public IEnumerator HalfHealthStaysInPhase1AndCrossingCancelsAttackOnlyOnce()
        {
            var states = new List<AlvidaBossState>();
            boss.StateChanged += states.Add;
            boss.ReceiveHit(Hit(375f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase1));
            Assert.That(combat.TryStartAttack(AlvidaAttack.Smash), Is.True);
            boss.ReceiveHit(Hit(1f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase2Transition));
            Assert.That(combat.Phase, Is.EqualTo(AlvidaAttackPhase.Idle));
            Assert.That(combat.TryStartAttack(AlvidaAttack.Sweep), Is.False);
            combat.Automatic = true;
            boss.ReceiveHit(Hit(15f));
            yield return new WaitForSeconds(0.25f);
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase2Transition));
            Assert.That(combat.Phase, Is.EqualTo(AlvidaAttackPhase.Idle));
            Assert.That(luffy.Health, Is.EqualTo(100f));
            yield return Until(() => boss.State == AlvidaBossState.Phase2);
            boss.ReceiveHit(Hit(10f));
            Assert.That(boss.Health, Is.EqualTo(349f));
            Assert.That(states, Is.EqualTo(new[] { AlvidaBossState.Phase2Transition, AlvidaBossState.Phase2 }));
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Anticipation);
        }

        [UnityTest]
        public IEnumerator OrdinaryDamageShowsHitWithExistingFacingThenReturnsToIdle()
        {
            var animator = boss.GetComponent<Animator>();
            var renderer = boss.GetComponent<SpriteRenderer>();
            luffyBody.position = new Vector2(alvidaBody.position.x - 1.8f, luffyBody.position.y);
            Physics2D.SyncTransforms();
            yield return Until(() => renderer.flipX);

            boss.ReceiveHit(Hit(8f));
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Hit"));
            Assert.That(renderer.sprite.name, Does.StartWith("Hit_"));
            Assert.That(renderer.flipX, Is.True);
            Assert.That(boss.Health, Is.EqualTo(742f));
            Assert.That(combat.Phase, Is.EqualTo(AlvidaAttackPhase.Idle));
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            Assert.That(renderer.sprite.name, Does.StartWith("Idle_"));
        }

        [UnityTest]
        public IEnumerator AttackAndEncounterStatesTakePriorityOverHit()
        {
            var animator = boss.GetComponent<Animator>();
            boss.ReceiveHit(Hit(8f));
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Hit"));

            Assert.That(combat.TryStartAttack(AlvidaAttack.Sweep), Is.True);
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Sweep"));
            boss.ReceiveHit(Hit(8f));
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Active);
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Sweep"), Is.True);
            Assert.That(luffy.Health, Is.EqualTo(84f));
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Idle);
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            Assert.That(animator.GetBool("ReactingToHit"), Is.False);

            boss.ReceiveHit(Hit(376f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase2Transition));
            yield return new WaitForSeconds(0.1f);
            Assert.That(animator.GetBool("ReactingToHit"), Is.False);
            yield return Until(() => boss.State == AlvidaBossState.Phase2);
            boss.ReceiveHit(Hit(8f));
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Hit"));

            boss.ReceiveHit(Hit(1000f));
            boss.ReceiveHit(Hit(10f));
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Vulnerable));
            Assert.That(boss.Health, Is.EqualTo(1f));
            boss.ReceiveHit(Hit(10f, HitDelivery.Bazooka));
            yield return new WaitForSeconds(0.1f);
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Defeated));
            Assert.That(boss.Health, Is.Zero);
            Assert.That(animator.GetBool("ReactingToHit"), Is.False);
        }

        [UnityTest]
        public IEnumerator EnragedSmashKeepsDamageAndTelegraphAndRecoversFaster()
        {
            yield return VerifyRecovery(AlvidaAttack.Smash, 30f, 0.8f);
        }

        [UnityTest]
        public IEnumerator EnragedImpactRecoversFasterWhileSweepKeepsItsRecovery()
        {
            yield return VerifyRecovery(AlvidaAttack.Impact, 24f, 0.8f);
            yield return VerifyRecovery(AlvidaAttack.Sweep, 16f, 1f);
        }

        [UnityTest]
        public IEnumerator NormalHitsStopAtTheFloorAndOnlyVulnerableBazookaEmitsDefeat()
        {
            var states = new List<AlvidaBossState>();
            int defeats = 0;
            boss.StateChanged += states.Add;
            boss.Defeated += () => defeats++;
            boss.ReceiveHit(Hit(12f, HitDelivery.Bazooka));
            Assert.That(boss.Health, Is.EqualTo(738f));
            Assert.That(defeats, Is.Zero);
            Assert.That(combat.TryStartAttack(AlvidaAttack.Sweep), Is.True);
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Active);
            boss.ReceiveHit(Hit(1000f));

            Assert.That(boss.Health, Is.EqualTo(1f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Vulnerable));
            Assert.That(boss.CanReceiveDamage, Is.True);
            Assert.That(combat.Phase, Is.EqualTo(AlvidaAttackPhase.Idle));
            combat.Automatic = true;
            foreach (HitDelivery delivery in new[] { HitDelivery.Standard, HitDelivery.ElasticAirKick,
                         HitDelivery.Sword, HitDelivery.PiratePunch, (HitDelivery)99 })
                boss.ReceiveHit(Hit(2000f, delivery));
            boss.ReceiveHit(Hit(0f, HitDelivery.Bazooka));
            yield return new WaitForSeconds(0.9f);
            Assert.That(combat.Phase, Is.EqualTo(AlvidaAttackPhase.Idle));
            Assert.That(combat.TryStartAttack(AlvidaAttack.Impact), Is.False);
            Assert.That(luffy.Health, Is.EqualTo(84f));
            Assert.That(boss.Health, Is.EqualTo(1f));
            Assert.That(defeats, Is.Zero);

            var hitbox = luffy.GetComponent<AttackHitbox>();
            var definition = new AttackDefinition(0.3f, 0.3f, 0.6f, Vector2.zero, Vector2.one,
                10f, Vector2.zero, HitReaction.Stagger, 0f);
            hitbox.BeginAttack();
            hitbox.SampleArea(definition, alvidaBody.position + Vector2.up, Vector2.one, -1, HitDelivery.Bazooka);
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Defeated));
            Assert.That(boss.Health, Is.Zero);
            Assert.That(boss.CanReceiveDamage, Is.False);
            boss.ReceiveHit(Hit(10f, HitDelivery.Bazooka));
            Assert.That(defeats, Is.EqualTo(1));
            Assert.That(states, Is.EqualTo(new[] { AlvidaBossState.Vulnerable, AlvidaBossState.Defeated }));
        }

        [UnityTest]
        public IEnumerator RestartRestoresBothActorsAndClearsPendingTransitionsAndDefeat()
        {
            var preview = boss.GetComponent<AlvidaCombatPreview>();
            boss.ReceiveHit(Hit(400f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase2Transition));
            preview.RestartEncounter();
            yield return new WaitForSeconds(0.75f);
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase1));
            Assert.That(boss.Health, Is.EqualTo(750f));
            boss.ReceiveHit(Hit(900f));
            boss.ReceiveHit(Hit(10f, HitDelivery.Bazooka));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Defeated));
            luffy.ReceiveMelee(30f, MeleeKind.Punch, alvidaBody.position);
            luffyBody.position += Vector2.right;
            preview.RestartEncounter();
            Assert.That(luffyBody.position, Is.EqualTo(luffy.GetComponent<PrototypeMovementBounds>().SpawnPosition));
            Assert.That(luffy.Health, Is.EqualTo(100f));
            Assert.That(luffy.Stamina, Is.EqualTo(100f));
            Assert.That(boss.Health, Is.EqualTo(750f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase1));
            yield return Until(() => combat.GetComponent<AlvidaMotor>().Supported);
            Assert.That(combat.TryStartAttack(AlvidaAttack.Sweep), Is.True);
        }

        private IEnumerator VerifyRecovery(AlvidaAttack attack, float damage, float recoveryScale)
        {
            if (boss.State == AlvidaBossState.Phase1)
            {
                boss.ReceiveHit(Hit(376f));
                yield return Until(() => boss.State == AlvidaBossState.Phase2);
            }

            var profile = combat.Profile(attack);
            float healthBefore = luffy.Health;
            double start = Time.timeAsDouble;
            Assert.That(combat.TryStartAttack(attack), Is.True);
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Active);
            AssertDuration(Time.fixedTimeAsDouble - start, profile.anticipation);
            Assert.That(luffy.Health, Is.EqualTo(healthBefore - damage));
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Recovery);
            double recovery = Time.fixedTimeAsDouble;
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Idle);
            AssertDuration(Time.fixedTimeAsDouble - recovery, profile.recovery * recoveryScale);
        }

        private static AttackHit Hit(float damage, HitDelivery delivery = HitDelivery.Standard) =>
            new(damage, Vector2.zero, HitReaction.Stagger, 0f, delivery);

        private static void AssertDuration(double actual, float expected) =>
            Assert.That(actual, Is.InRange(expected - 0.001, expected + Time.fixedDeltaTime + 0.001));

        private static IEnumerator Until(System.Func<bool> condition, string message = null)
        {
            for (int step = 0; step < 250 && !condition(); step++)
                yield return new WaitForFixedUpdate();
            Assert.That(condition(), Is.True, message);
        }
    }
}
#endif
