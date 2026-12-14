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
    public sealed class LuffyBazookaTests
    {
        private LuffyBazooka bazooka;
        private LuffyBazookaPresentation presentation;
        private LuffyPistol pistol;
        private LuffyGatlingGun gatling;
        private LuffySpecialPowers powers;
        private LuffyCombat combat;
        private LuffyDefense defense;
        private LuffyMotor motor;
        private Rigidbody2D body;
        private AttackHitbox hitbox;
        private AlvidaBoss boss;
        private TrainingTarget target;
        private Keyboard keyboard;
        private int previousCaptureFramerate;
        private bool previousRunInBackground;
        private InputSettings.BackgroundBehavior previousFocus;
        private InputSettings.EditorInputBehaviorInPlayMode previousRouting;

        [UnitySetUp]
        public IEnumerator LoadPreview()
        {
            previousCaptureFramerate = Time.captureFramerate;
            previousRunInBackground = Application.runInBackground;
            previousFocus = InputSystem.settings.backgroundBehavior;
            previousRouting = InputSystem.settings.editorInputBehaviorInPlayMode;
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/_Game/Scenes/BazookaCombatPreview.unity", new LoadSceneParameters(LoadSceneMode.Single));
            keyboard = InputSystem.AddDevice<Keyboard>();
            bazooka = Object.FindAnyObjectByType<LuffyBazooka>();
            Assert.That(bazooka, Is.Not.Null);
            presentation = bazooka.GetComponent<LuffyBazookaPresentation>();
            Assert.That(presentation, Is.Not.Null);
            pistol = bazooka.GetComponent<LuffyPistol>();
            gatling = bazooka.GetComponent<LuffyGatlingGun>();
            powers = bazooka.GetComponent<LuffySpecialPowers>();
            combat = bazooka.GetComponent<LuffyCombat>();
            defense = bazooka.GetComponent<LuffyDefense>();
            motor = bazooka.GetComponent<LuffyMotor>();
            body = bazooka.GetComponent<Rigidbody2D>();
            hitbox = bazooka.GetComponent<AttackHitbox>();
            target = Object.FindAnyObjectByType<TrainingTarget>();
            boss = Object.FindAnyObjectByType<AlvidaBoss>();
            yield return Until(() => motor.IsGrounded, "Luffy did not reach the deck.");
        }

        [UnityTearDown]
        public IEnumerator RestoreInput()
        {
            Time.captureFramerate = previousCaptureFramerate;
            if (keyboard != null)
                InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = previousFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = previousRouting;
            Application.runInBackground = previousRunInBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator RealSequenceUnlocksBazookaAndChargesItOnce()
        {
            Press(Key.U);
            yield return new WaitForSeconds(0.08f);
            Assert.That(bazooka.Phase, Is.EqualTo(BazookaPhase.Idle));
            Assert.That(presentation.Exposure, Is.Zero);
            Assert.That(powers.Energy, Is.EqualTo(100f));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Pistol));
            yield return PlayPistol();
            Press(Key.U);
            yield return new WaitForSeconds(0.08f);
            Assert.That(bazooka.Phase, Is.EqualTo(BazookaPhase.Idle));
            Assert.That(powers.Energy, Is.EqualTo(80f));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            yield return PlayGatling();
            Assert.That(powers.Inspect(SpecialPower.Bazooka).EnergyShortfall, Is.GreaterThan(0f));
            Press(Key.U);
            yield return new WaitForSeconds(0.08f);
            Assert.That(bazooka.Phase, Is.EqualTo(BazookaPhase.Idle));
            Assert.That(presentation.Exposure, Is.Zero);
            Press();
            yield return null;
            yield return Until(() => powers.Energy >= powers.MaximumEnergy, "Bazooka energy did not recover.");
            float energy = powers.Energy;
            var phases = new List<BazookaPhase>();
            double accepted = 0d;
            bazooka.PhaseChanged += phase =>
            {
                phases.Add(phase);
                if (phase == BazookaPhase.Preparation)
                    accepted = Time.fixedTimeAsDouble;
            };
            var close = CloneTarget(body.position.x + 0.55f);
            close.GetComponent<BoxCollider2D>().isTrigger = true;
            Physics2D.SyncTransforms();

            Press(Key.U);
            yield return Until(() => bazooka.Phase == BazookaPhase.Preparation, "Bazooka did not start.");
            Assert.That(powers.Energy, Is.EqualTo(energy - 50f).Within(1f));
            Assert.That(presentation.Exposure, Is.EqualTo(1));
            Assert.That(powers.NextRequiredPower, Is.Null);
            Assert.That(powers.Inspect(SpecialPower.Bazooka).CooldownRemaining, Is.EqualTo(6d).Within(0.05d));
            Assert.That(powers.Inspect(SpecialPower.Pistol).Unlocked, Is.True);
            Assert.That(powers.Inspect(SpecialPower.GatlingGun).Unlocked, Is.True);
            Assert.That(target.HitCount, Is.EqualTo(9));

            yield return Until(() => hitbox.IsActive, "Bazooka did not reach the first useful tick.");
            Assert.That(Time.fixedTimeAsDouble - accepted, Is.EqualTo(0.52d).Within(0.001d));
            Assert.That(bazooka.Phase, Is.EqualTo(BazookaPhase.Extension));
            Assert.That(close.HitCount, Is.EqualTo(1));
            Assert.That(close.LastHit.Damage, Is.EqualTo(65f));
            yield return Until(() => bazooka.Phase == BazookaPhase.Impact, "Bazooka did not reach impact.");
            Assert.That(target.HitCount, Is.EqualTo(10));
            Assert.That(close.HitCount, Is.EqualTo(1));
            Assert.That(target.LastHit.Damage, Is.EqualTo(65f));
            Assert.That(target.LastHit.Reaction, Is.EqualTo(HitReaction.Knockback));
            Assert.That(target.LastHit.Delivery, Is.EqualTo(HitDelivery.Bazooka));
            yield return Until(() => bazooka.Phase == BazookaPhase.Idle, "Bazooka did not recover.");
            Assert.That(target.HitCount, Is.EqualTo(10));
            Assert.That(hitbox.IsActive, Is.False);
            AssertLayersCleared();
            Assert.That(phases, Is.EqualTo(new[] { BazookaPhase.Preparation, BazookaPhase.Extension, BazookaPhase.Impact,
                BazookaPhase.Retraction, BazookaPhase.Recovery, BazookaPhase.Idle }));
            Press();
            yield return null;
            Press(Key.U);
            yield return new WaitForSeconds(0.08f);
            var cooldown = powers.Inspect(SpecialPower.Bazooka);
            Assert.That(cooldown.CooldownRemaining, Is.GreaterThan(0d));
            Assert.That(cooldown.EnergyShortfall, Is.Zero);
            AssertLayersCleared();
        }

        [UnityTest]
        public IEnumerator AuthenticBazookaCanOpenVulnerabilityButOnlyALaterHitFinishes()
        {
            yield return PlayPistol();
            yield return PlayGatling();
            var extra = boss.gameObject.AddComponent<BoxCollider2D>();
            extra.isTrigger = true;
            extra.offset = Vector2.up * 0.9f;
            extra.size = new Vector2(1f, 1.7f);
            Physics2D.SyncTransforms();

            boss.ReceiveHit(new AttackHit(700f, Vector2.zero, HitReaction.Stagger, 0f));
            Assert.That(boss.Health, Is.EqualTo(50f));
            yield return Turn(-1);
            yield return Until(() => powers.Inspect(SpecialPower.Bazooka).Ready, "Bazooka was not ready.");
            int defeats = 0;
            boss.Defeated += () => defeats++;
            var animator = boss.GetComponent<Animator>();
            var renderer = boss.GetComponent<SpriteRenderer>();

            yield return PlayBazooka();
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Vulnerable));
            Assert.That(boss.Health, Is.EqualTo(1f));
            Assert.That(defeats, Is.Zero);
            Assert.That(animator.GetBool("Defeated"), Is.False);
            bool facingLeft = renderer.flipX;

            var funding = bazooka.GetComponent<AlvidaFinisherFunding>();
            Assert.That(funding.IsAvailable, Is.True);
            Press();
            yield return null;
            yield return Until(() => powers.Inspect(SpecialPower.Bazooka).Ready, "Bazooka could not be retried.");
            yield return PlayBazooka();

            Assert.That(boss.Health, Is.Zero);
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Defeated));
            Assert.That(defeats, Is.EqualTo(1));
            Assert.That(funding.IsAvailable, Is.False);
            Assert.That(boss.GetComponent<AlvidaCombat>().TryStartAttack(AlvidaAttack.Sweep), Is.False);
            var body = boss.GetComponent<Rigidbody2D>();
            Assert.That(body.linearVelocityX, Is.EqualTo(0f).Within(0.01f));
            Vector2 defeatedPosition = body.position;
            yield return Until(() => renderer.sprite.name == "Defeat_08", "The final defeat frame did not appear.");
            yield return new WaitForSeconds(1.7f);
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Defeat"), Is.True);
            Assert.That(renderer.sprite.name, Is.EqualTo("Defeat_08"));
            Assert.That(renderer.flipX, Is.EqualTo(facingLeft));
            Assert.That(Vector2.Distance(body.position, defeatedPosition), Is.LessThan(0.02f));
            Assert.That(boss.GetComponent<AlvidaCombat>().Phase, Is.EqualTo(AlvidaAttackPhase.Idle));

            boss.ResetEncounter();
            yield return Until(() => !animator.GetCurrentAnimatorStateInfo(0).IsName("Defeat"),
                "The encounter reset did not clear the defeat pose.");
            Assert.That(boss.Health, Is.EqualTo(750f));
        }

        [UnityTest]
        public IEnumerator FundedMissLeavesAlvidaVulnerableAndRealRetryWorksAfterCooldown()
        {
            boss.ReceiveHit(new AttackHit(800f, Vector2.zero, HitReaction.Stagger, 0f));
            yield return PlayPistol();
            yield return PlayGatling();
            // Gatling completes before regeneration starts; commit Bazooka before the missing energy returns.
            Assert.That(powers.Inspect(SpecialPower.Bazooka).UsesFinisherFunding, Is.True);
            Press(Key.U);
            yield return Until(() => bazooka.Phase == BazookaPhase.Preparation, "Funded launch did not start.");
            Assert.That(powers.Energy, Is.Zero);
            Assert.That(bazooka.Facing, Is.EqualTo(1));
            Assert.That(boss.Health, Is.EqualTo(1f));
            yield return Until(() => bazooka.Phase == BazookaPhase.Idle, "Miss did not recover.");
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Vulnerable));
            Assert.That(boss.GetComponent<Animator>().GetBool("Defeated"), Is.False);
            AssertLayersCleared();
            Assert.That(powers.Inspect(SpecialPower.Bazooka).Ready, Is.False);
            yield return Turn(-1);
            yield return Until(() => powers.Inspect(SpecialPower.Bazooka).Ready, "The miss blocked retry.");
            yield return PlayBazooka();
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Defeated));
        }

        [UnityTest]
        public IEnumerator ForwardHitDeduplicatesAndExcludesOutOfRangeAndCoby()
        {
            yield return PlayPistol();
            yield return PlayGatling();
            var secondCollider = target.gameObject.AddComponent<BoxCollider2D>();
            secondCollider.isTrigger = true;
            secondCollider.size = target.GetComponent<BoxCollider2D>().size;
            var far = CloneTarget(3.65f);
            var rear = CloneTarget(-0.7f);
            var overlapping = rear.gameObject.AddComponent<BoxCollider2D>();
            overlapping.offset = Vector2.right * 2f;
            overlapping.isTrigger = true;
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            Assert.That(coby, Is.Not.Null);
            coby.enabled = false;
            var cobyBody = coby.GetComponent<Rigidbody2D>();
            cobyBody.position = new Vector2(2f, 0.95f);
            coby.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
            Physics2D.SyncTransforms();

            yield return Until(() => powers.Inspect(SpecialPower.Bazooka).Ready, "Bazooka was not ready.");
            yield return PlayBazooka();
            Assert.That(target.HitCount, Is.EqualTo(10));
            Assert.That(far.HitCount, Is.Zero);
            Assert.That(rear.HitCount, Is.Zero);
            Assert.That(coby.GetComponent<DamageReceiver>(), Is.Null);
            Assert.That(cobyBody.position.x, Is.EqualTo(2f).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator GuardRejectsBazookaAndRespawnCancelsItsLiveWindow()
        {
            yield return PlayPistol();
            yield return PlayGatling();
            yield return Until(() => powers.Inspect(SpecialPower.Bazooka).Ready, "Bazooka was not ready.");
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Luffy did not guard.");
            float energy = powers.Energy;
            Press(Key.LeftShift, Key.U);
            yield return new WaitForSeconds(0.09f);
            Assert.That(bazooka.Phase, Is.EqualTo(BazookaPhase.Idle));
            Assert.That(powers.Energy, Is.GreaterThanOrEqualTo(energy));
            Assert.That(defense.Stamina, Is.EqualTo(100f));
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Bazooka));
            Press();
            yield return Until(() => !defense.IsGuarding, "Guard did not release.");

            Press(Key.U);
            yield return Until(() => hitbox.IsActive, "Bazooka did not open its hitbox.");
            int hits = target.HitCount;
            bazooka.GetComponent<PrototypeMovementBounds>().RespawnAtStart();
            Assert.That(bazooka.Phase, Is.EqualTo(BazookaPhase.Idle));
            Assert.That(hitbox.IsActive, Is.False);
            Assert.That(combat.IsAttacking, Is.False);
            AssertLayersCleared();
            Assert.That(defense.Stamina, Is.EqualTo(100f));
            Assert.That(powers.NextRequiredPower, Is.Null);
            Assert.That(powers.Inspect(SpecialPower.Bazooka).CooldownRemaining, Is.GreaterThan(0d));
            yield return new WaitForSeconds(0.35f);
            Assert.That(target.HitCount, Is.EqualTo(hits));
        }

        [UnityTest]
        public IEnumerator ElevenExposuresStayAttachedAndHitHealthyAlvidaOnlyOnce()
        {
            // Sample each rendered pose even when the batch runner is under load.
            Time.captureFramerate = 100;
            yield return PlayPistol();
            yield return PlayGatling();
            yield return Turn(-1);
            yield return Until(() => powers.Inspect(SpecialPower.Bazooka).Ready, "Bazooka was not ready.");
            float initialHealth = boss.Health;
            int defeats = 0;
            boss.Defeated += () => defeats++;
            var phases = new Dictionary<BazookaPhase, double>();
            bazooka.PhaseChanged += phase => phases[phase] = Time.fixedTimeAsDouble;
            Press(Key.U);
            yield return Until(() => presentation.Exposure == 1, "Preparation was not presented.");
            var exposures = new List<int>();
            bool sampledPeak = false;
            while (bazooka.Phase != BazookaPhase.Idle)
            {
                int exposure = presentation.Exposure;
                if (!exposures.Contains(exposure))
                    exposures.Add(exposure);
                Assert.That(Renderer("Body").flipX, Is.True);
                foreach (string side in new[] { "Left", "Right" })
                {
                    Assert.That(Renderer(side + " Arm").enabled, Is.EqualTo(exposure < 11));
                    Assert.That(Renderer(side + " Palm").enabled, Is.EqualTo(exposure < 11));
                }
                if (exposure == 7 && !sampledPeak)
                {
                    AssertPeakPair("Left", new Vector2(585, 14), 129);
                    AssertPeakPair("Right", new Vector2(562, -11), 170);
                    Assert.That(Renderer("Left Arm").sortingOrder, Is.LessThan(Renderer("Body").sortingOrder));
                    Assert.That(Renderer("Body").sortingOrder, Is.LessThan(Renderer("Right Arm").sortingOrder));
                    Assert.That(Renderer("Right Palm").sortingOrder, Is.GreaterThan(Renderer("Right Arm").sortingOrder));
                    Assert.That(Renderer("Left Palm").sortingOrder, Is.GreaterThan(Renderer("Right Palm").sortingOrder));
                    sampledPeak = true;
                }
                if (exposure >= 8)
                    Assert.That(hitbox.IsActive, Is.False);
                yield return new WaitForFixedUpdate();
            }
            Assert.That(exposures, Is.EqualTo(System.Linq.Enumerable.Range(1, 11)));
            Assert.That(sampledPeak, Is.True);
            Assert.That(boss.Health, Is.EqualTo(initialHealth - 120f));
            Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Phase1));
            Assert.That(defeats, Is.Zero);
            double start = phases[BazookaPhase.Preparation];
            Assert.That(phases[BazookaPhase.Extension] - start, Is.EqualTo(0.50d).Within(0.001d));
            Assert.That(phases[BazookaPhase.Impact] - start, Is.EqualTo(0.58d).Within(0.001d));
            Assert.That(phases[BazookaPhase.Retraction] - start, Is.EqualTo(0.66d).Within(0.001d));
            Assert.That(phases[BazookaPhase.Recovery] - start, Is.EqualTo(0.86d).Within(0.001d));
            AssertLayersCleared();
            var animator = bazooka.GetComponent<Animator>();
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("CombatIdle"),
                "Luffy did not return to CombatIdle.");
        }

        [UnityTest]
        public IEnumerator DisablingClosesBothPairsAndSceneReloadDiscardsTheLayers()
        {
            // Exposure 5 spans 20 ms in LateUpdate. Sample twice per pose even in batch mode.
            Time.captureFramerate = 100;
            yield return PlayPistol();
            yield return PlayGatling();
            yield return Until(() => powers.Inspect(SpecialPower.Bazooka).Ready, "Bazooka was not ready.");
            Press(Key.U);
            yield return Until(() => bazooka.Phase == BazookaPhase.Extension, "Bazooka did not extend.");
            double deadline = Time.timeAsDouble + 9d;
            while (bazooka.Phase == BazookaPhase.Extension && presentation.Exposure < 5 &&
                   Time.timeAsDouble < deadline)
                yield return null;
            Assert.That(presentation.Exposure, Is.EqualTo(5), "Skipped Bazooka extension pose.");
            int hits = target.HitCount;
            var oldBody = Renderer("Body");
            bazooka.enabled = false;
            Assert.That(hitbox.IsActive, Is.False);
            AssertLayersCleared();
            yield return new WaitForSeconds(0.20f);
            Assert.That(target.HitCount, Is.EqualTo(hits));
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/_Game/Scenes/BazookaCombatPreview.unity", new LoadSceneParameters(LoadSceneMode.Single));
            Assert.That(oldBody == null, Is.True);
            var fresh = Object.FindAnyObjectByType<LuffyBazookaPresentation>();
            Assert.That(fresh.Exposure, Is.Zero);
            Assert.That(fresh.transform.Find("Bazooka Body"), Is.Null);
        }

        private SpriteRenderer Renderer(string layer) =>
            bazooka.transform.Find("Bazooka " + layer).GetComponent<SpriteRenderer>();

        private void AssertLayersCleared()
        {
            Assert.That(presentation.Exposure, Is.Zero);
            Assert.That(bazooka.transform.Find("Visual").GetComponent<SpriteRenderer>().forceRenderingOff, Is.False);
            foreach (string layer in new[] { "Body", "Left Arm", "Right Arm", "Left Palm", "Right Palm" })
            {
                var child = bazooka.transform.Find("Bazooka " + layer);
                if (child != null)
                    Assert.That(child.GetComponent<SpriteRenderer>().enabled, Is.False, layer);
            }
        }

        private void AssertPeakPair(string side, Vector2 authoredSpan, int wristY)
        {
            var arm = Renderer(side + " Arm");
            var palm = Renderer(side + " Palm");
            Assert.That(arm.flipX && palm.flipX, Is.True);
            Assert.That(palm.sprite.name, Is.EqualTo("Bazooka_" + side + "_Push"));
            Assert.That(palm.transform.localPosition.x - 17f / 192f, Is.EqualTo(-3f).Within(0.001f));
            Assert.That(palm.transform.localPosition.y, Is.EqualTo(-0.9f + (354f - wristY) / 192f).Within(0.001f));
            Vector3 endpoint = arm.transform.TransformPoint(new Vector3(-authoredSpan.x, authoredSpan.y, 0f) / 192f);
            Assert.That(Vector3.Distance(endpoint, palm.transform.position), Is.LessThan(0.001f));
        }

        private IEnumerator PlayPistol()
        {
            Press(Key.L);
            yield return Until(() => pistol.Phase == PistolPhase.Preparation, "Pistol did not start.");
            yield return Until(() => pistol.Phase == PistolPhase.Idle, "Pistol did not finish.");
        }

        private IEnumerator PlayGatling()
        {
            Press(Key.I);
            yield return Until(() => gatling.Phase == GatlingPhase.Preparation, "Gatling did not start.");
            yield return Until(() => gatling.Phase == GatlingPhase.Idle, "Gatling did not finish.");
        }

        private IEnumerator PlayBazooka()
        {
            Press(Key.U);
            yield return Until(() => bazooka.Phase == BazookaPhase.Preparation, "Bazooka did not start.");
            yield return Until(() => bazooka.Phase == BazookaPhase.Idle, "Bazooka did not finish.");
        }

        private IEnumerator Turn(int facing)
        {
            Press(facing < 0 ? Key.LeftArrow : Key.RightArrow);
            yield return Until(() => motor.FacingDirection == facing, "Luffy did not turn.");
            Press();
            yield return Until(() => Mathf.Abs(body.linearVelocityX) < 0.01f, "Luffy did not stop.");
        }

        private TrainingTarget CloneTarget(float x) =>
            Object.Instantiate(target.gameObject, new Vector3(x, target.transform.position.y, 0f),
                Quaternion.identity).GetComponent<TrainingTarget>();

        private void Press(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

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
