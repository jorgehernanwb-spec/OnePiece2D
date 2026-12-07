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
    public sealed class LuffyGatlingTests
    {
        private LuffyGatlingGun gatling;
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
            Assert.That(powers.Energy, Is.EqualTo(100f));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Pistol));

            Press(Key.L);
            yield return Until(() => pistol.Phase == PistolPhase.Preparation, "Pistol did not start.");
            Press(Key.I);
            yield return new WaitForSeconds(0.08f);
            Assert.That(gatling.Phase, Is.EqualTo(GatlingPhase.Idle));
            Assert.That(powers.Energy, Is.EqualTo(80f));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            yield return Until(() => pistol.Phase == PistolPhase.Idle, "Pistol did not finish.");

            Press();
            yield return null;
            Press(Key.I);
            yield return Until(() => gatling.Phase == GatlingPhase.Preparation, "Gatling did not start.");
            Assert.That(powers.Energy, Is.EqualTo(45f));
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
            Assert.That(boss.Health, Is.EqualTo(before - 40f));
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
            yield return new WaitForSeconds(0.35f);
            Assert.That(target.HitCount, Is.EqualTo(totalHits));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Bazooka));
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
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            Assert.That(powers.Inspect(SpecialPower.GatlingGun).CooldownRemaining, Is.Zero);
            Assert.That(powers.Energy, Is.GreaterThanOrEqualTo(80f));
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
