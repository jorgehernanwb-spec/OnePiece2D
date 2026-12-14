using Game.Combat;
using UnityEngine;

using Game.Audio;

namespace Game.Enemies
{
    public enum SwordsmanState { Idle, Chase, Attack, Hit, Knockback, Knockdown, GetUp, Defeated, Jump }

    [RequireComponent(typeof(SwordsmanMotor), typeof(SwordsmanSword), typeof(SwordsmanPresentation))]
    public sealed class PirateSwordsman : EncounterPirate
    {
        [SerializeField, Min(0.1f)] private float detectionRange = 5f;
        [SerializeField, Min(0.1f)] private float pursuitRange = 7f;
        [SerializeField, Min(0f)] private float pursuitZoneMargin = 3f;
        [SerializeField, Min(0f)] private float pursuitExitGrace = 1f;
        [SerializeField, Min(0f)] private float sightGrace = 0.8f;
        [SerializeField, Min(0.1f)] private float attackRange = 1.13f;
        [SerializeField, Min(0)] private float attackHeightTolerance = 0.65f;
        [SerializeField, Min(0.02f)] private float fallDuration = 0.40f;
        [SerializeField, Min(0)] private float knockdownHold = 0.45f;
        [SerializeField, Min(0.02f)] private float getUpDuration = 0.40f;
        [SerializeField, Min(0)] private float defeatedHold = 2f;
        [SerializeField, Min(0.02f)] private float fadeDuration = 0.5f;
        [SerializeField] private float removalBelowY = -7f;
        [SerializeField] private bool elasticKickKnocksDown = true;

        private SwordsmanSword sword;
        private SwordsmanPresentation presentation;
        private LuffyDefense target;
        private Collider2D targetCollider;
        private SwordsmanJumpPlanner jump;
        private double enteredAt;
        private double settledAt = -1;
        private float stateDuration;
        private float reactionVelocity;
        private bool hasTarget;
        private double outsideSince = -1;
        private double lastSightAt;

        public SwordsmanState State { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            sword = GetComponent<SwordsmanSword>();
            presentation = GetComponent<SwordsmanPresentation>();
            jump = GetComponent<SwordsmanJumpPlanner>();
        }

        protected override void Start()
        {
            base.Start();
            if (!isActiveAndEnabled)
                return;

            target = FindAnyObjectByType<LuffyDefense>();
            if (target != null)
            {
                motor.IgnoreActor(target);
                targetCollider = target.GetComponent<Collider2D>();
            }
        }

        protected override void ResetAction() => StopPursuit();

        private void FixedUpdate()
        {
            double now = Time.fixedTimeAsDouble;
            float elapsed = (float)(now - enteredAt);
            if (motor.Position.y < removalBelowY)
            {
                sword.End();
                Destroy(gameObject);
                return;
            }

            switch (State)
            {
                case SwordsmanState.Defeated:
                    UpdateDefeat(now, elapsed);
                    break;
                case SwordsmanState.Jump:
                    if (jump.HasLanded)
                    {
                        motor.Stop();
                        SetState(SwordsmanState.Idle);
                    }
                    break;
                case SwordsmanState.Attack:
                    if (target == null || !target.IsAvailableForCombat)
                    {
                        SetState(SwordsmanState.Idle);
                        break;
                    }
                    motor.Stop();
                    if (elapsed < stateDuration)
                        sword.Tick(elapsed, motor, target);
                    else
                        SetState(SwordsmanState.Idle);
                    break;
                case SwordsmanState.Hit:
                case SwordsmanState.Knockback:
                    if (elapsed < stateDuration)
                        motor.React(reactionVelocity);
                    else
                    {
                        motor.Stop();
                        SetState(SwordsmanState.Idle);
                        UpdateAwareness(now);
                    }
                    break;
                case SwordsmanState.Knockdown:
                    motor.React(elapsed < fallDuration ? reactionVelocity : 0f);
                    if (elapsed >= stateDuration && motor.Supported)
                        SetState(SwordsmanState.GetUp, getUpDuration);
                    break;
                case SwordsmanState.GetUp:
                    motor.Stop();
                    if (elapsed >= stateDuration)
                        SetState(SwordsmanState.Idle);
                    break;
                default:
                    UpdateAwareness(now);
                    break;
            }
            presentation.Face(motor.Facing);
        }

        public override void ReceiveHit(AttackHit hit)
        {
            if (!CanReceiveDamage)
                return;

            ApplyDamage(hit.Damage);
            if (Health == 0f)
            {
                motor.Stop();
                SetState(SwordsmanState.Defeated, fallDuration);
                return;
            }

            // Further damage is allowed during recovery without restarting the reaction.
            if (State == SwordsmanState.Knockdown || State == SwordsmanState.GetUp)
                return;
            bool knockdown = hit.Reaction == HitReaction.Knockdown
                || (elasticKickKnocksDown && hit.Delivery == HitDelivery.ElasticAirKick);
            if (!knockdown && (State == SwordsmanState.Hit || State == SwordsmanState.Knockback))
                return;

            float duration = Mathf.Max(0.08f, hit.ReactionDuration);
            if (State == SwordsmanState.Attack)
            {
                double now = Time.timeAsDouble;
                float elapsed = (float)(now - enteredAt);
                if (!knockdown && sword.TryBrace(hit, elapsed))
                {
                    presentation.FlashImpact();
                    return;
                }

                sword.Interrupt(now, elapsed);
            }

            reactionVelocity = hit.Push.x / (knockdown ? fallDuration : duration);
            if (knockdown)
                SetState(SwordsmanState.Knockdown, fallDuration + knockdownHold);
            else
                SetState(hit.Reaction == HitReaction.Knockback ? SwordsmanState.Knockback : SwordsmanState.Hit, duration);
        }

        private void UpdateAwareness(double now)
        {
            if (target == null || !target.IsAvailableForCombat)
            {
                StopPursuit();
                return;
            }

            Vector2 aim = target.ProjectileAimPoint;
            Vector2 delta = aim - motor.Position;
            float range = hasTarget ? Mathf.Max(detectionRange, pursuitRange) : detectionRange;
            bool inZone = encounter == null || (hasTarget
                ? encounter.IsWithinPursuitZone(aim, pursuitZoneMargin)
                : encounter.IsActiveFor(aim));
            if (delta.sqrMagnitude > range * range || !inZone)
            {
                encounter?.Release(this);
                motor.Stop();
                if (outsideSince < 0)
                    outsideSince = now;
                if (!hasTarget || now - outsideSince >= pursuitExitGrace)
                    StopPursuit();
                return;
            }

            outsideSince = -1;
            bool visible = motor.HasSight(aim);
            bool higher = delta.y > 0.45f;
            var feet = new Vector2(targetCollider.bounds.center.x, targetCollider.bounds.min.y);
            if (jump != null && higher && jump.TryLaunch(feet, requireRise: true))
            {
                hasTarget = true;
                lastSightAt = now;
                motor.Face(delta.x);
                SetState(SwordsmanState.Jump);
                return;
            }

            if (!visible)
            {
                encounter?.Release(this);
                motor.Stop();
                if (!hasTarget || now - lastSightAt >= sightGrace)
                    StopPursuit();
                else
                    SetState(SwordsmanState.Chase);
                return;
            }

            lastSightAt = now;
            hasTarget = true;
            motor.Face(delta.x);
            if (Mathf.Abs(delta.x) <= attackRange && Mathf.Abs(delta.y) <= attackHeightTolerance)
            {
                motor.Stop();
                bool ready = motor.Supported && sword.IsReady(now);
                if (!ready)
                    encounter?.Release(this);
                if (ready && (encounter == null || encounter.TryAttack(this, now)))
                {
                    sword.Begin(now);
                    SetState(SwordsmanState.Attack, sword.Duration);
                }
                else
                    SetState(SwordsmanState.Idle);
                return;
            }

            encounter?.Release(this);
            SetState(SwordsmanState.Chase);
            if (!motor.Chase(encounter != null ? encounter.ApproachSpeed(this, motor.Position, delta) : 1f) && jump != null && jump.TryLaunch(feet, requireRise: false))
                SetState(SwordsmanState.Jump);
        }

        private void StopPursuit()
        {
            hasTarget = false;
            outsideSince = -1;
            encounter?.Release(this);
            motor.Stop();
            SetState(SwordsmanState.Idle);
        }

        private void SetState(SwordsmanState next, float duration = 0f)
        {
            if (State == next)
                return;
            if (State == SwordsmanState.Attack)
                sword.End();
            if (State == SwordsmanState.Attack || next is SwordsmanState.Hit or SwordsmanState.Knockback
                or SwordsmanState.Knockdown or SwordsmanState.GetUp or SwordsmanState.Defeated or SwordsmanState.Jump)
                encounter?.Release(this);

            State = next;
            if (next == SwordsmanState.Attack)
                ShipAudio.Play(ShipCue.Sword, this);
            enteredAt = Time.timeAsDouble;
            stateDuration = duration;
            presentation.Play(next, next == SwordsmanState.Knockdown ? fallDuration : duration);
        }

        private void UpdateDefeat(double now, float elapsed)
        {
            motor.Stop();
            if (elapsed < fallDuration || !motor.Supported)
                return;
            if (settledAt < 0)
            {
                settledAt = now;
                NotifyDefeatedOnGround();
            }

            float fading = (float)(now - settledAt) - defeatedHold;
            if (fading < 0f)
                return;
            presentation.Fade(1f - Mathf.Clamp01(fading / fadeDuration));
            if (fading >= fadeDuration)
                Destroy(gameObject);
        }
    }
}
