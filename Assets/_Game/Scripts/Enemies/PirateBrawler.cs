using Game.Combat;
using Game.Player;
using UnityEngine;

using Game.Audio;

namespace Game.Enemies
{
    public enum BrawlerState
    {
        Idle, Chase, Approach, AttackA, AttackB, Recovery, Hit, Knockdown, GetUp,
        Defeated, Jump, Fall, Land
    }

    [RequireComponent(typeof(SwordsmanJumpPlanner), typeof(AttackHitbox), typeof(BrawlerPresentation))]
    public sealed class PirateBrawler : EncounterPirate
    {
        [SerializeField, Min(0.1f)] private float detectionRange = 4.5f;
        [SerializeField, Min(0.1f)] private float platformPursuitRange = 7f;
        [SerializeField, Min(0.02f)] private float turnDeadZone = 0.15f;
        [SerializeField, Min(0.1f)] private float routeProbeInterval = 0.25f;
        [SerializeField, Min(0.1f)] private float routeTargetTolerance = 0.4f;
        [SerializeField, Min(0.1f)] private float closeRange = 1.32f;
        [SerializeField, Min(0.1f)] private float wideRange = 1.58f;
        [SerializeField, Min(0)] private float attackHeightTolerance = 0.55f;
        [SerializeField, Min(0)] private float platformRiseThreshold = 0.45f;
        [SerializeField] private AttackDefinition punchA = new(0.64f, 0.28f / 0.64f, 0.40f / 0.64f,
            new Vector2(0.93f, 0f), new Vector2(1.18f, 0.9f), 22.5f,
            new Vector2(0.52f, 0f), HitReaction.Knockback, 0.16f);
        [SerializeField] private AttackDefinition punchB = new(0.98f, 0.45f / 0.98f, 0.67f / 0.98f,
            new Vector2(1.04f, 0f), new Vector2(1.52f, 1.05f), 27f,
            new Vector2(0.94f, 0f), HitReaction.Stagger, 0.28f);
        [SerializeField, Min(0.02f)] private float recoveryA = 0.34f;
        [SerializeField, Min(0.02f)] private float recoveryB = 0.53f;
        [SerializeField, Min(0f)] private float windupLightHitDamage = 8f;
        [SerializeField, Range(0.1f, 1f)] private float staggerMultiplier = 0.65f;
        [SerializeField, Range(0.1f, 1f)] private float reactionPushMultiplier = 0.55f;
        [SerializeField, Min(0.02f)] private float fallDuration = 0.36f;
        [SerializeField, Min(0)] private float knockdownHold = 0.32f;
        [SerializeField, Min(0.02f)] private float getUpDuration = 0.32f;
        [SerializeField, Min(0.02f)] private float landDuration = 0.18f;
        [SerializeField, Min(0.02f)] private float deathDuration = 0.55f;
        [SerializeField, Min(0)] private float defeatedHold = 2f;
        [SerializeField, Min(0.02f)] private float fadeDuration = 0.5f;
        [SerializeField] private float returnBelowY = -7f;

        private BrawlerPresentation presentation;
        private SwordsmanJumpPlanner jump;
        private AttackHitbox hitbox;
        private Rigidbody2D body;
        private BoxCollider2D hull;
        private LuffyDefense target;
        private LuffyMotor targetMotor;
        private Collider2D targetCollider;
        private AttackDefinition currentAttack;
        private bool preferWidePunch;
        private bool resistedWindupHit;
        private double enteredAt;
        private double settledAt = -1;
        private float stateDuration;
        private float reactionVelocity;
        private double nextRouteProbe;
        private float? takeoffX;
        private Vector2 routeTarget;
        private Vector2? lastGroundedTargetFeet;
        private const float TakeoffTolerance = 0.01f;

        public BrawlerState State { get; private set; }
        public int AttacksStarted { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            presentation = GetComponent<BrawlerPresentation>();
            jump = GetComponent<SwordsmanJumpPlanner>();
            hitbox = GetComponent<AttackHitbox>();
            body = GetComponent<Rigidbody2D>();
            hull = GetComponent<BoxCollider2D>();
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
                targetMotor = target.GetComponent<LuffyMotor>();
            }
        }

        protected override void ResetAction()
        {
            preferWidePunch = false;
            ForgetTarget();
            Enter(BrawlerState.Idle);
        }

        protected override void OnDisable()
        {
            hitbox.EndAttack();
            base.OnDisable();
        }

        private void FixedUpdate()
        {
            double now = Time.fixedTimeAsDouble;
            float elapsed = (float)(now - enteredAt);
            if (motor.Position.y < returnBelowY)
            {
                if (State == BrawlerState.Defeated)
                    Destroy(gameObject);
                else
                    ReturnToEncounterStart();
                return;
            }

            switch (State)
            {
                case BrawlerState.AttackA:
                case BrawlerState.AttackB:
                    TickAttack(elapsed);
                    break;
                case BrawlerState.Recovery:
                    motor.Stop();
                    if (elapsed >= stateDuration)
                    {
                        Enter(BrawlerState.Idle);
                        TickAwareness(now);
                    }
                    break;
                case BrawlerState.GetUp:
                case BrawlerState.Land:
                    motor.Stop();
                    if (elapsed >= stateDuration)
                        Enter(BrawlerState.Idle);
                    break;
                case BrawlerState.Hit:
                    motor.React(reactionVelocity);
                    if (elapsed >= stateDuration)
                        Enter(jump.HasLanded ? BrawlerState.Idle : BrawlerState.Fall);
                    break;
                case BrawlerState.Knockdown:
                    motor.React(elapsed < fallDuration ? reactionVelocity : 0f);
                    if (elapsed >= stateDuration && jump.HasLanded)
                        Enter(BrawlerState.GetUp, getUpDuration);
                    break;
                case BrawlerState.Jump:
                case BrawlerState.Fall:
                    if (jump.HasLanded)
                        Enter(BrawlerState.Land, landDuration);
                    else if (body.linearVelocityY <= 0f)
                        Enter(BrawlerState.Fall);
                    break;
                case BrawlerState.Defeated:
                    TickDefeat(now, elapsed);
                    break;
                default:
                    TickAwareness(now);
                    break;
            }
        }

        public override void ReceiveHit(AttackHit hit)
        {
            if (!CanReceiveDamage)
                return;

            ClearRoute();
            ApplyDamage(hit.Damage);
            if (Health == 0f)
            {
                motor.Stop();
                Enter(BrawlerState.Defeated, deathDuration);
                return;
            }

            if (State is BrawlerState.Knockdown or BrawlerState.GetUp)
                return;

            bool knockdown = hit.Reaction == HitReaction.Knockdown
                || hit.Delivery == HitDelivery.ElasticAirKick;
            if (!knockdown && State == BrawlerState.Hit)
                return;

            float duration = Mathf.Max(Time.fixedDeltaTime, hit.ReactionDuration * staggerMultiplier);
            if (!knockdown && TryResistWindupHit(hit))
            {
                presentation.FlashResistedHit(duration);
                return;
            }

            reactionVelocity = hit.Push.x * reactionPushMultiplier / (knockdown ? fallDuration : duration);
            Enter(knockdown ? BrawlerState.Knockdown : BrawlerState.Hit,
                knockdown ? fallDuration + knockdownHold : duration);
        }

        private bool TryResistWindupHit(AttackHit hit)
        {
            if (State is not (BrawlerState.AttackA or BrawlerState.AttackB)
                || resistedWindupHit || hit.Reaction != HitReaction.Stagger || hit.Damage > windupLightHitDamage)
                return false;

            double elapsed = Time.timeAsDouble - enteredAt;
            if (elapsed >= currentAttack.duration * currentAttack.impactStart)
                return false;

            resistedWindupHit = true;
            return true;
        }

        private void TickAwareness(double now)
        {
            if (!motor.Supported)
            {
                Enter(BrawlerState.Fall);
                return;
            }

            if (target == null || !target.IsAvailableForCombat)
            {
                ForgetTarget();
                Wait();
                return;
            }

            Vector2 point = target.ProjectileAimPoint;
            Vector2 delta = point - motor.Position;
            var currentFeet = new Vector2(targetCollider.bounds.center.x, targetCollider.bounds.min.y);
            if (targetMotor != null && targetMotor.IsGrounded)
                lastGroundedTargetFeet = currentFeet;

            Vector2 feet = lastGroundedTargetFeet ?? currentFeet;
            float rise = feet.y - hull.bounds.min.y;
            bool higher = rise > platformRiseThreshold;
            bool lower = rise < -platformRiseThreshold;
            float range = higher || lower ? Mathf.Max(detectionRange, platformPursuitRange) : detectionRange;
            if (delta.sqrMagnitude > range * range)
            {
                ForgetTarget();
                Wait();
                return;
            }

            if (Mathf.Abs(delta.x) > turnDeadZone)
                Face(delta.x);

            if (higher || lower)
            {
                encounter?.Release(this);
                NavigatePlatform(now, feet, higher, lower);
                return;
            }

            bool visible = motor.HasSight(point);
            float distance = Mathf.Abs(delta.x);
            bool wide = preferWidePunch || distance > closeRange;
            if (visible && Mathf.Abs(delta.y) <= attackHeightTolerance && distance <= (wide ? wideRange : closeRange))
            {
                if (delta.x * Facing <= 0f)
                {
                    Wait();
                    return;
                }

                ClearRoute();
                motor.Stop();
                Enter(BrawlerState.Approach);
                if (encounter == null || encounter.TryAttack(this, now))
                {
                    currentAttack = wide ? punchB : punchA;
                    preferWidePunch = !wide;
                    resistedWindupHit = false;
                    hitbox.BeginAttack();
                    AttacksStarted++;
                    Enter(wide ? BrawlerState.AttackB : BrawlerState.AttackA, currentAttack.duration);
                }
                return;
            }

            encounter?.Release(this);
            if (distance <= turnDeadZone)
            {
                Wait();
                return;
            }

            if (motor.WalkTowards(point.x, encounter != null ? encounter.ApproachSpeed(this, motor.Position, delta) : 1f))
            {
                ClearRoute();
                Enter(BrawlerState.Chase);
            }
            else
                NavigatePlatform(now, feet, higher: false, lower: false);
        }

        private void NavigatePlatform(double now, Vector2 feet, bool higher, bool lower)
        {
            if ((feet - routeTarget).sqrMagnitude > routeTargetTolerance * routeTargetTolerance)
                ClearRoute();

            if (!takeoffX.HasValue && now >= nextRouteProbe)
            {
                routeTarget = feet;
                nextRouteProbe = now + routeProbeInterval;
                if (jump.TryPlanRoute(feet, higher, lower, out float plannedX))
                    takeoffX = plannedX;
            }

            if (takeoffX is float x)
            {
                float distance = x - motor.Position.x;
                if (Mathf.Abs(distance) <= TakeoffTolerance)
                {
                    takeoffX = null;
                    if (jump.TryLaunchRoute(feet, higher, lower))
                    {
                        Face(body.linearVelocityX);
                        Enter(BrawlerState.Jump);
                        return;
                    }
                }
                else if (motor.WalkTowards(x, 1f))
                {
                    Face(distance);
                    Enter(BrawlerState.Chase);
                    return;
                }
                else
                    takeoffX = null;
            }

            float horizontal = feet.x - motor.Position.x;
            if ((higher || lower) && Mathf.Abs(horizontal) > wideRange && motor.WalkTowards(feet.x, 1f))
            {
                Face(horizontal);
                Enter(BrawlerState.Chase);
                return;
            }

            Wait();
        }

        private void ForgetTarget()
        {
            lastGroundedTargetFeet = null;
            ClearRoute();
        }

        private void ClearRoute()
        {
            takeoffX = null;
            nextRouteProbe = 0;
        }

        private void Face(float horizontal)
        {
            motor.Face(horizontal);
            presentation.Face(Facing);
        }

        private void Wait()
        {
            encounter?.Release(this);
            motor.Stop();
            Enter(BrawlerState.Idle);
        }

        private void TickAttack(float elapsed)
        {
            motor.Stop();
            if (elapsed >= stateDuration || target == null || !target.IsAvailableForCombat || !motor.Supported)
            {
                Enter(BrawlerState.Recovery, State == BrawlerState.AttackA ? recoveryA : recoveryB);
                return;
            }

            Vector2 point = target.ProjectileAimPoint;
            if ((point.x - motor.Position.x) * Facing > 0f && motor.HasSight(point))
                hitbox.Sample(currentAttack, motor.Position, Facing, elapsed / stateDuration, HitDelivery.PiratePunch);
            else
                hitbox.EndAttack();
        }

        private void Enter(BrawlerState next, float duration = 0f)
        {
            if (State == next)
                return;

            if (State is BrawlerState.AttackA or BrawlerState.AttackB)
            {
                hitbox.EndAttack();
                encounter?.Release(this);
            }
            else if (next is BrawlerState.Hit or BrawlerState.Knockdown or BrawlerState.Defeated
                or BrawlerState.Jump or BrawlerState.Fall)
                encounter?.Release(this);

            BrawlerState previous = State;
            State = next;
            if (next is BrawlerState.AttackA or BrawlerState.AttackB)
                ShipAudio.Play(ShipCue.Punch, this);
            enteredAt = Time.timeAsDouble;
            if (next == BrawlerState.Defeated)
            {
                stateDuration = presentation.PlayDefeat(previous, duration);
                return;
            }

            stateDuration = duration;
            presentation.Play(next, next == BrawlerState.Knockdown ? fallDuration : duration);
        }

        private void TickDefeat(double now, float elapsed)
        {
            motor.Stop();
            if (elapsed < stateDuration || !jump.HasLanded)
                return;

            if (settledAt < 0)
            {
                settledAt = now;
                presentation.HoldDefeatedPose();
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
