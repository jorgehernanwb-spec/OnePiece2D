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
    public sealed class AlvidaCombatTests
    {
        private AlvidaCombat combat;
        private AlvidaMotor motor;
        private LuffyDefense defender;
        private LuffyMotor luffy;
        private Rigidbody2D alvidaBody;
        private Rigidbody2D luffyBody;
        private Keyboard keyboard;
        private InputSettings.BackgroundBehavior backgroundBehavior;
        private InputSettings.EditorInputBehaviorInPlayMode editorInputBehavior;

        [UnitySetUp]
        public IEnumerator LoadPreview()
        {
            backgroundBehavior = InputSystem.settings.backgroundBehavior;
            editorInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/_Game/Scenes/AlvidaCombatPreview.unity", new LoadSceneParameters(LoadSceneMode.Single));
            keyboard = InputSystem.AddDevice<Keyboard>();
            combat = Object.FindAnyObjectByType<AlvidaCombat>();
            Assert.That(combat, Is.Not.Null);
            combat.Automatic = false;
            motor = combat.GetComponent<AlvidaMotor>();
            defender = combat.Target;
            Assert.That(defender, Is.Not.Null);
            luffy = defender.GetComponent<LuffyMotor>();
            alvidaBody = combat.GetComponent<Rigidbody2D>();
            luffyBody = defender.GetComponent<Rigidbody2D>();
            yield return Until(() => motor.Supported && luffy.IsGrounded);
            yield return Until(() => Mathf.Abs(luffyBody.position.x - alvidaBody.position.x - 1.8f) < 0.02f);
        }

        [UnityTearDown]
        public IEnumerator ReleaseKeyboard()
        {
            if (keyboard != null)
                InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = backgroundBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode = editorInputBehavior;
            yield return null;
        }

        [UnityTest]
        public IEnumerator SweepUsesItsOwnTimingsAndDeals16Once() =>
            VerifyDamageAndTiming(AlvidaAttack.Sweep, 16f);

        [UnityTest]
        public IEnumerator SweepShowsItsPhaseSpritesAndMirrorsWhenFacingLeft()
        {
            var renderer = combat.GetComponent<SpriteRenderer>();
            var animator = combat.GetComponent<Animator>();
            Assert.That(combat.TryStartAttack(AlvidaAttack.Sweep), Is.True);
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Sweep, AlvidaAttackPhase.Anticipation, 1, 3);
            Assert.That(renderer.flipX, Is.False);
            Assert.That(defender.Health, Is.EqualTo(100f));
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Sweep, AlvidaAttackPhase.Active, 4, 5);
            Assert.That(defender.Health, Is.EqualTo(84f));
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Sweep, AlvidaAttackPhase.Recovery, 6, 8);
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Idle
                && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));

            luffyBody.position = new Vector2(alvidaBody.position.x - 1.8f, luffyBody.position.y);
            Physics2D.SyncTransforms();
            Assert.That(combat.TryStartAttack(AlvidaAttack.Sweep), Is.True);
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Sweep, AlvidaAttackPhase.Anticipation, 1, 3);
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Sweep, AlvidaAttackPhase.Active, 4, 5);
            Assert.That(renderer.flipX, Is.True);
            Assert.That(combat.AttackArea.xMax, Is.LessThan(alvidaBody.position.x));
            combat.enabled = false;
            yield return Until(() => !animator.GetCurrentAnimatorStateInfo(0).IsName("Sweep"));
            Assert.That(renderer.sprite.name, Does.Not.StartWith("Sweep_"));
        }

        [UnityTest]
        public IEnumerator SmashUsesItsOwnTimingsAndDeals30Once() =>
            VerifyDamageAndTiming(AlvidaAttack.Smash, 30f);

        [UnityTest]
        public IEnumerator SmashShowsTheRaisedMaceAndDustDuringActiveThenReturnsToIdle()
        {
            var renderer = combat.GetComponent<SpriteRenderer>();
            var animator = combat.GetComponent<Animator>();
            luffyBody.position = new Vector2(alvidaBody.position.x - 1.8f, luffyBody.position.y);
            Physics2D.SyncTransforms();

            Assert.That(combat.TryStartAttack(AlvidaAttack.Smash), Is.True);
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Smash, AlvidaAttackPhase.Anticipation, 1, 3);
            Assert.That(defender.Health, Is.EqualTo(100f));
            Assert.That(renderer.flipX, Is.True);
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Smash, AlvidaAttackPhase.Active, 4, 4);
            Assert.That(defender.Health, Is.EqualTo(70f));
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Smash, AlvidaAttackPhase.Active, 5, 5);
            Assert.That(renderer.flipX, Is.True);
            Assert.That(combat.AttackArea.xMax, Is.LessThan(alvidaBody.position.x));
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Smash, AlvidaAttackPhase.Recovery, 6, 8);
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Idle
                && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            Assert.That(renderer.sprite.name, Does.StartWith("Idle_"));
        }

        [UnityTest]
        public IEnumerator ImpactUsesItsOwnTimingsAndDeals24Once() =>
            VerifyDamageAndTiming(AlvidaAttack.Impact, 24f);

        [UnityTest]
        public IEnumerator ImpactShowsTheDeckStrikeDuringActiveAndReturnsToIdleWhenFacingLeft()
        {
            var renderer = combat.GetComponent<SpriteRenderer>();
            var animator = combat.GetComponent<Animator>();
            luffyBody.position = new Vector2(alvidaBody.position.x - 1.8f, luffyBody.position.y);
            Physics2D.SyncTransforms();

            Assert.That(combat.TryStartAttack(AlvidaAttack.Impact), Is.True);
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Impact, AlvidaAttackPhase.Anticipation, 1, 3);
            Assert.That(defender.Health, Is.EqualTo(100f));
            Assert.That(renderer.flipX, Is.True);
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Impact, AlvidaAttackPhase.Active, 4, 4);
            Assert.That(renderer.flipX, Is.True);
            var profile = combat.Profile(AlvidaAttack.Impact);
            Assert.That(combat.AttackArea.center.x, Is.EqualTo(alvidaBody.position.x - profile.offset.x).Within(0.001f));
            Assert.That(defender.Health, Is.EqualTo(76f));
            yield return ExpectAttackFrame(renderer, AlvidaAttack.Impact, AlvidaAttackPhase.Recovery, 5, 6);
            Assert.That(defender.Health, Is.EqualTo(76f));
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Idle
                && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            Assert.That(renderer.sprite.name, Does.StartWith("Idle_"));
        }

        [UnityTest]
        public IEnumerator SweepConsumesFrontGuardOnce() => VerifyGuard(AlvidaAttack.Sweep, 2.4f, 80f);

        [UnityTest]
        public IEnumerator SmashConsumesFrontGuardOnce() => VerifyGuard(AlvidaAttack.Smash, 10.5f, 75f);

        [UnityTest]
        public IEnumerator ImpactConsumesFrontGuardOnce() => VerifyGuard(AlvidaAttack.Impact, 8.4f, 75f);

        [UnityTest]
        public IEnumerator RearGuardTakesFullSmashDamage()
        {
            Press(Key.LeftShift);
            yield return Until(() => defender.IsGuarding);
            Assert.That(defender.Facing, Is.EqualTo(1));
            Assert.That(combat.TryStartAttack(AlvidaAttack.Smash), Is.True);
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Recovery);
            Assert.That(defender.LastImpact, Is.EqualTo(DefenseImpact.Rear));
            Assert.That(defender.Health, Is.EqualTo(70f));
            Assert.That(defender.Stamina, Is.EqualTo(100f));
        }

        [UnityTest]
        public IEnumerator AutomaticAttacksWaitForRangeAndRotateAtStoppingDistance()
        {
            luffyBody.position += Vector2.right * 2.6f;
            Physics2D.SyncTransforms();
            combat.Automatic = true;
            yield return new WaitForFixedUpdate();
            Assert.That(combat.Phase, Is.EqualTo(AlvidaAttackPhase.Idle));

            luffyBody.position = new Vector2(alvidaBody.position.x + 2.4f, luffyBody.position.y);
            Physics2D.SyncTransforms();
            foreach (AlvidaAttack attack in new[] { AlvidaAttack.Sweep, AlvidaAttack.Smash, AlvidaAttack.Impact })
            {
                yield return Until(() => combat.Phase == AlvidaAttackPhase.Anticipation);
                Assert.That(luffyBody.position.x - alvidaBody.position.x, Is.EqualTo(1.8f).Within(0.035f));
                Assert.That(combat.CurrentAttack, Is.EqualTo(attack));
                yield return Until(() => combat.Phase == AlvidaAttackPhase.Recovery);
                yield return Until(() => combat.Phase == AlvidaAttackPhase.Idle);
            }
        }

        [UnityTest]
        public IEnumerator MovingOutOfRangeDuringAnticipationAvoidsSweepAndUnlocksApproach()
        {
            float start = alvidaBody.position.x;
            Assert.That(combat.TryStartAttack(AlvidaAttack.Sweep), Is.True);
            luffyBody.position += Vector2.right * 1.0f;
            Physics2D.SyncTransforms();
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Recovery);
            Assert.That(defender.Health, Is.EqualTo(100f));
            Assert.That(alvidaBody.position.x, Is.EqualTo(start).Within(0.01f));
            Assert.That(combat.GetComponent<Animator>().GetBool("Walking"), Is.False);
            yield return Until(() => alvidaBody.linearVelocityX > 0.2f);
        }

        [UnityTest]
        public IEnumerator ImpactMissesAboveDeckAndCannotHitOnEntryDuringRecovery()
        {
            Vector2 grounded = luffyBody.position;
            Assert.That(combat.TryStartAttack(AlvidaAttack.Impact), Is.True);
            luffyBody.gravityScale = 0f;
            luffyBody.linearVelocity = Vector2.zero;
            luffyBody.position = grounded + Vector2.up * 0.9f;
            Physics2D.SyncTransforms();
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Recovery);
            luffyBody.position = grounded;
            Physics2D.SyncTransforms();
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Idle);
            Assert.That(defender.Health, Is.EqualTo(100f));
        }

        [UnityTest]
        public IEnumerator ActiveSmashCanHitOnEntryAndKeepsItsTelegraphedFacing()
        {
            Vector2 initial = luffyBody.position;
            luffyBody.position = new Vector2(alvidaBody.position.x - 1.8f, initial.y);
            Physics2D.SyncTransforms();
            Assert.That(combat.TryStartAttack(AlvidaAttack.Smash), Is.True);
            Assert.That(combat.GetComponent<SpriteRenderer>().flipX, Is.True);
            luffyBody.position = initial;
            Physics2D.SyncTransforms();
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Active);
            Assert.That(combat.AttackArea.xMax, Is.LessThan(alvidaBody.position.x));
            Assert.That(defender.Health, Is.EqualTo(100f));
            luffyBody.position = new Vector2(alvidaBody.position.x - 1.8f, initial.y);
            Physics2D.SyncTransforms();
            yield return Until(() => defender.Health < 100f);
            Assert.That(defender.Health, Is.EqualTo(70f));
        }

        [UnityTest]
        public IEnumerator DisablingCombatCancelsDamageAndReleasesMovement()
        {
            Assert.That(combat.TryStartAttack(AlvidaAttack.Smash), Is.True);
            combat.enabled = false;
            Assert.That(combat.Phase, Is.EqualTo(AlvidaAttackPhase.Idle));
            Assert.That(combat.TryStartAttack(AlvidaAttack.Sweep), Is.False);
            luffyBody.position += Vector2.right;
            Physics2D.SyncTransforms();
            yield return Until(() => alvidaBody.linearVelocityX > 0.2f);
            yield return new WaitForSeconds(0.8f);
            Assert.That(defender.Health, Is.EqualTo(100f));
        }

        private IEnumerator ExpectAttackFrame(SpriteRenderer renderer, AlvidaAttack attack, AlvidaAttackPhase phase,
            int first, int last)
        {
            string[] frames = new string[last - first + 1];
            for (int i = first; i <= last; i++)
                frames[i - first] = $"{attack}_{i:00}";
            yield return Until(() => combat.Phase == phase && System.Array.IndexOf(frames, renderer.sprite.name) >= 0);
        }

        private IEnumerator VerifyDamageAndTiming(AlvidaAttack attack, float damage)
        {
            AlvidaAttackProfile profile = combat.Profile(attack);
            double began = Time.timeAsDouble;
            Assert.That(combat.TryStartAttack(attack), Is.True);
            Assert.That(combat.Phase, Is.EqualTo(AlvidaAttackPhase.Anticipation));
            Assert.That(combat.TryStartAttack(attack), Is.False);
            yield return new WaitForSeconds(profile.anticipation / 2f);
            Assert.That(combat.Phase, Is.EqualTo(AlvidaAttackPhase.Anticipation));
            Assert.That(defender.Health, Is.EqualTo(100f));

            yield return Until(() => combat.Phase == AlvidaAttackPhase.Active);
            double active = Time.fixedTimeAsDouble;
            AssertDuration(active - began, profile.anticipation);
            Assert.That(defender.Health, Is.EqualTo(100f - damage));
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Recovery);
            double recovery = Time.fixedTimeAsDouble;
            AssertDuration(recovery - active, profile.active);
            Assert.That(combat.TryStartAttack(attack), Is.False);
            Assert.That(defender.Health, Is.EqualTo(100f - damage));
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Idle);
            AssertDuration(Time.fixedTimeAsDouble - recovery, profile.recovery);
            Assert.That(combat.TryStartAttack(attack), Is.True);
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Recovery);
            Assert.That(defender.Health, Is.EqualTo(100f - 2f * damage));
        }

        private IEnumerator VerifyGuard(AlvidaAttack attack, float damage, float stamina)
        {
            Press(Key.LeftArrow);
            yield return Until(() => defender.Facing == -1);
            Press(Key.LeftShift);
            yield return Until(() => defender.IsGuarding);
            Assert.That(combat.TryStartAttack(attack), Is.True);
            yield return Until(() => combat.Phase == AlvidaAttackPhase.Recovery);
            Assert.That(defender.LastImpact, Is.EqualTo(DefenseImpact.Blocked));
            Assert.That(defender.Health, Is.EqualTo(100f - damage).Within(0.01f));
            Assert.That(defender.Stamina, Is.EqualTo(stamina));
        }

        private void Press(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        private static void AssertDuration(double actual, float expected) =>
            Assert.That(actual, Is.InRange(expected - 0.001, expected + Time.fixedDeltaTime + 0.001));

        private static IEnumerator Until(System.Func<bool> condition)
        {
            for (int step = 0; step < 250 && !condition(); step++)
                yield return new WaitForFixedUpdate();
            Assert.That(condition(), Is.True);
        }
    }
}
#endif
