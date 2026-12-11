using System.Collections.Generic;
using Game.Combat;
using UnityEngine;
using UnityEngine.Serialization;

using Game.Audio;

namespace Game.Enemies
{
    public enum GunnerState { Idle, Reposition, Aim, Shoot, Reload, GunBash, Hit, Knockdown, GetUp, Defeated, Jump, Fall, Land }

    [RequireComponent(typeof(SwordsmanJumpPlanner), typeof(GunnerPresentation), typeof(AttackHitbox))]
    public sealed class PirateGunner : EncounterPirate
    {
        [SerializeField, Min(0.1f)] private float detectionRange = 18f;
        [SerializeField, Min(0.1f)] private float firingRange = 17.5f;
        [SerializeField] private Vector2 combatZoneOffsets = new(-1.7f, 15.8f);
        [SerializeField] private bool requireInitialApproach;
        [SerializeField, Min(0.1f)] private float initialApproachRange = 5.5f;
        [FormerlySerializedAs("knifeRange")]
        [SerializeField, Min(0.1f)] private float gunBashRange = 1.2f;
        [FormerlySerializedAs("knifeRecovery")]
        [SerializeField, Min(0f)] private float gunBashRecovery = 0.65f;
        [FormerlySerializedAs("knife")]
        [SerializeField] private AttackDefinition gunBash = new(0.42f, 0.25f / 0.42f, 0.34f / 0.42f,
            new Vector2(0.65f, 0f), new Vector2(1.1f, 0.7f), 7f, Vector2.zero, HitReaction.Stagger, 0.12f);
        [SerializeField, Min(0f)] private float verticalAimTolerance = 1.05f;
        [SerializeField, Min(0f)] private float maximumShotSlope = 0.35f;
        [FormerlySerializedAs("knifeHeightTolerance")]
        [SerializeField, Min(0f)] private float gunBashHeightTolerance = 0.65f;
        [SerializeField, Min(0.1f)] private float idealDistance = 5f;
        [SerializeField, Min(0.1f)] private float retreatDistance = 3f;
        [SerializeField, Min(0.1f)] private float minimumSafetyDistance = 1.6f;
        [SerializeField, Min(0.45f)] private float escapePlatformRise = 0.85f;
        [SerializeField, Min(0.1f)] private float aimDuration = 0.45f;
        [SerializeField, Min(0.02f)] private float shootDuration = 0.30f;
        [SerializeField, Range(0f, 1f)] private float shotFrame = 1f / 6f;
        [SerializeField, Min(0.1f)] private float reloadDuration = 1.50f;
        [SerializeField, Min(0f)] private float shotDamage = 12f;
        [SerializeField, Min(0.1f)] private float projectileSpeed = 12f;
        [SerializeField, Min(0.1f)] private float reflectionRange = 10f;
        [SerializeField] private LayerMask terrain = ~0;
        [SerializeField] private Sprite bulletSprite;
        [SerializeField] private Vector2 muzzleOffset;
        [SerializeField, Min(0.02f)] private float knockdownFall = 0.38f;
        [SerializeField, Min(0f)] private float knockdownHold = 0.58f;
        [SerializeField, Min(0.02f)] private float getUpDuration = 0.45f;
        [SerializeField, Min(0.02f)] private float landDuration = 0.18f;
        [SerializeField, Min(0.02f)] private float deathDuration = 0.60f;
        [SerializeField, Min(0f)] private float defeatedHold = 2f;
        [SerializeField, Min(0.02f)] private float fadeDuration = 0.50f;
        [SerializeField] private float removalBelowY = -7f;

        private const float PlatformHeight = 0.45f;
        private readonly List<Collider2D> nearbyActors = new();
        private readonly List<RaycastHit2D> sightHits = new();
        private GunnerPresentation presentation;
        private AttackHitbox gunBashHitbox;
        private SwordsmanJumpPlanner jump;
        private Rigidbody2D body;
        private BoxCollider2D hull;
        private LuffyDefense target;
        private Collider2D targetHull;
        private double enteredAt;
        private double reloadUntil;
        private double nextRouteProbe;
        private double settledAt = -1;
        private float? takeoffX;
        private Vector2 routeTarget;
        private float stateDuration;
        private float reactionSpeed;
        private bool fired;
        private bool engaged;
        private bool retreating;
        private bool escapeRoute;
        private Vector2 combatZone;

        public GunnerState State { get; private set; }
        internal override bool IgnoreEncounterBodyCollisions => false;
        public bool IsTelegraphing => State == GunnerState.Aim || (State == GunnerState.Shoot && !fired);
        public int ShotsFired { get; private set; }
        public Vector2 MuzzlePosition => motor.Position + new Vector2(muzzleOffset.x * Facing, muzzleOffset.y);

        protected override void Awake()
        {
            base.Awake();
            presentation = GetComponent<GunnerPresentation>();
            gunBashHitbox = GetComponent<AttackHitbox>();
            jump = GetComponent<SwordsmanJumpPlanner>();
            body = GetComponent<Rigidbody2D>();
            hull = GetComponent<BoxCollider2D>();
        }

        protected override void Start()
        {
            base.Start();
            if (!isActiveAndEnabled)
                return;

            combatZone = Vector2.one * motor.Position.x + combatZoneOffsets;
            engaged = !requireInitialApproach;
            target = FindAnyObjectByType<LuffyDefense>();
            if (target != null)
            {
                targetHull = target.GetComponent<Collider2D>();
                motor.IgnoreActor(target);
            }
        }

        protected override void ResetAction()
        {
            engaged = !requireInitialApproach;
            retreating = false;
            reloadUntil = 0;
            takeoffX = null;
            Enter(GunnerState.Idle);
        }

        protected override void OnDisable()
        {
            if (State == GunnerState.GunBash)
                Enter(GunnerState.Idle);
            base.OnDisable();
        }

        private void FixedUpdate()
        {
            double now = Time.fixedTimeAsDouble;
            float elapsed = (float)(now - enteredAt);
            if (motor.Position.y < removalBelowY)
            {
                if (State == GunnerState.Defeated)
                    Destroy(gameObject);
                else
                    ReturnToEncounterStart();
                return;
            }

            switch (State)
            {
                case GunnerState.Defeated:
                    TickDefeat(now, elapsed);
                    break;
                case GunnerState.Aim:
                case GunnerState.Shoot:
                    TickShot(now, elapsed);
                    break;
                case GunnerState.GunBash:
                    TickGunBash(now, elapsed);
                    break;
                case GunnerState.Hit:
                    if (elapsed < stateDuration)
                        motor.React(reactionSpeed);
                    else
                        Resume(now);
                    break;
                case GunnerState.Knockdown:
                    motor.React(elapsed < knockdownFall ? reactionSpeed : 0f);
                    if (elapsed >= stateDuration && jump.HasLanded)
                        Enter(GunnerState.GetUp, getUpDuration);
                    break;
                case GunnerState.Reload:
                    Detect(now);
                    break;
                case GunnerState.GetUp:
                case GunnerState.Land:
                    motor.Stop();
                    if (elapsed >= stateDuration)
                        Resume(now);
                    break;
                case GunnerState.Jump:
                case GunnerState.Fall:
                    if (jump.HasLanded)
                    {
                        motor.Stop();
                        Enter(GunnerState.Land, landDuration);
                    }
                    else if (body.linearVelocityY <= 0f)
                        Enter(GunnerState.Fall);
                    break;
                default:
                    Detect(now);
                    break;
            }
        }

        public override void ReceiveHit(AttackHit hit)
        {
            if (!CanReceiveDamage)
                return;

            ApplyDamage(hit.Damage);
            if (Health == 0f)
            {
                motor.Stop();
                Enter(GunnerState.Defeated, deathDuration);
                return;
            }

            if (State is GunnerState.Knockdown or GunnerState.GetUp)
                return;

            bool down = hit.Reaction == HitReaction.Knockdown || hit.Delivery == HitDelivery.ElasticAirKick;
            if (State == GunnerState.Hit && !down)
                return;

            takeoffX = null;
            float duration = Mathf.Max(0.08f, hit.ReactionDuration);
            reactionSpeed = hit.Push.x / (down ? knockdownFall : duration);
            Enter(down ? GunnerState.Knockdown : GunnerState.Hit,
                down ? knockdownFall + knockdownHold : duration);
        }

        private void Resume(double now)
        {
            Enter(GunnerState.Idle);
            Detect(now);
        }

        private void Detect(double now)
        {
            if (!motor.Supported)
            {
                Enter(GunnerState.Fall);
                return;
            }

            if (target == null || !target.IsAvailableForCombat ||
                ((Vector2)target.ProjectileAimPoint - motor.Position).sqrMagnitude > detectionRange * detectionRange)
            {
                Wait();
                return;
            }

            Vector2 point = targetHull.bounds.center;
            Vector2 delta = point - motor.Position;
            if (point.x < combatZone.x || point.x > combatZone.y ||
                (!engaged && delta.sqrMagnitude > initialApproachRange * initialApproachRange))
            {
                retreating = false;
                Wait();
                return;
            }

            engaged = true;
            Face(delta.x);
            var feet = new Vector2(point.x, targetHull.bounds.min.y);
            float height = feet.y - hull.bounds.min.y;
            bool wantsPlatform = Mathf.Abs(height) > PlatformHeight;
            float distance = Mathf.Abs(delta.x);
            retreating = !wantsPlatform && distance < (retreating ? idealDistance : retreatDistance);
            if (retreating && TryRetreat(now, point.x))
            {
                encounter?.Release(this);
                return;
            }

            if (retreating && IsGunBashRange(delta) && presentation.HasGunBash && motor.HasSight(point))
            {
                motor.Stop();
                if (encounter == null || encounter.TryAttack(this, now))
                {
                    gunBashHitbox.BeginAttack();
                    Enter(GunnerState.GunBash, gunBash.duration * gunBash.impactEnd + gunBashRecovery);
                }
                else
                    Enter(GunnerState.Idle);
                return;
            }

            if (now < reloadUntil)
            {
                motor.Stop();
                Enter(GunnerState.Reload, (float)(reloadUntil - now));
                return;
            }

            bool canShoot = distance >= minimumSafetyDistance && TryAim(out _);
            if (!retreating && (height > PlatformHeight || !canShoot) && TryNavigate(now, feet, height, combatZone))
            {
                encounter?.Release(this);
                return;
            }

            if (canShoot)
            {
                motor.Stop();
                if (encounter == null || encounter.TryAttack(this, now))
                    Enter(GunnerState.Aim, aimDuration);
                else
                    Enter(GunnerState.Idle);
                return;
            }

            encounter?.Release(this);
            if (!retreating && TryWalk(point.x))
                Enter(GunnerState.Reposition);
            else
                Wait();
        }

        private bool TryRetreat(double now, float threatX)
        {
            float direction = -Facing;
            float desiredX = threatX + direction * idealDistance;
            if (!(escapeRoute && takeoffX.HasValue) && TryWalk(desiredX))
            {
                takeoffX = null;
                Enter(GunnerState.Reposition);
                return true;
            }

            float awayFrom = motor.Position.x + direction * 0.15f;
            var limits = direction < 0 ? new Vector2(combatZone.x, awayFrom) : new Vector2(awayFrom, combatZone.y);
            var destination = new Vector2(desiredX, hull.bounds.min.y + escapePlatformRise);
            return TryNavigate(now, destination, escapePlatformRise, limits, escape: true);
        }

        private bool TryNavigate(double now, Vector2 feet, float height, Vector2 landingLimits, bool escape = false)
        {
            bool higher = height > PlatformHeight;
            bool lower = height < -PlatformHeight;
            if (escapeRoute != escape || (feet - routeTarget).sqrMagnitude > 0.16f)
            {
                takeoffX = null;
                nextRouteProbe = 0;
            }

            escapeRoute = escape;
            if (!takeoffX.HasValue && now >= nextRouteProbe)
            {
                routeTarget = feet;
                nextRouteProbe = now + 0.25;
                if (jump.TryPlanRoute(feet, higher, lower, out float planned, landingLimits))
                    takeoffX = planned;
            }

            if (takeoffX is not float x)
                return false;

            float delta = x - motor.Position.x;
            if (Mathf.Abs(delta) > 0.015f && TryWalk(x))
            {
                Face(delta);
                Enter(GunnerState.Reposition);
                return true;
            }

            takeoffX = null;
            if (Mathf.Abs(delta) > 0.015f || !jump.TryLaunchRoute(feet, higher, lower, landingLimits))
                return false;

            Face(body.linearVelocityX);
            Enter(GunnerState.Jump);
            return true;
        }

        private bool TryWalk(float x)
        {
            x = Mathf.Clamp(x, combatZone.x, combatZone.y);
            float delta = x - motor.Position.x;
            if (Mathf.Abs(delta) < 0.01f)
                return false;

            var bounds = hull.bounds;
            var center = (Vector2)bounds.center + Vector2.right * (Mathf.Sign(delta) * 0.08f);
            var filter = new ContactFilter2D { useTriggers = false };
            Physics2D.OverlapBox(center, bounds.size, 0f, filter, nearbyActors);
            foreach (var candidate in nearbyActors)
            {
                var actor = candidate.GetComponentInParent<DamageReceiver>();
                if (actor != null && actor != this && actor != target && actor.CanReceiveDamage &&
                    (candidate.bounds.center.x - motor.Position.x) * delta > 0f)
                    return false;
            }
            return motor.WalkTowards(x, 1f);
        }

        internal bool IsGunBashRange(Vector2 delta) =>
            delta.x * Facing > 0f && Mathf.Abs(delta.x) <= gunBashRange &&
            Mathf.Abs(delta.y) <= gunBashHeightTolerance;

        private void TickGunBash(double now, float elapsed)
        {
            motor.Stop();
            if (elapsed >= stateDuration)
            {
                Resume(now);
                return;
            }
            if (!motor.Supported || target == null || !target.IsAvailableForCombat)
            {
                Enter(GunnerState.Idle);
                return;
            }

            float progress = elapsed / gunBash.duration;
            bool impact = gunBash.IsImpact(progress);
            presentation.SampleGunBash(elapsed, gunBash.duration * gunBash.impactStart,
                gunBash.duration * gunBash.impactEnd, stateDuration);
            if (impact && IsGunBashRange((Vector2)targetHull.bounds.center - motor.Position) &&
                motor.HasSight(targetHull.bounds.center))
                gunBashHitbox.Sample(gunBash, motor.Position, Facing, progress, HitDelivery.Sword);
            else
                gunBashHitbox.EndAttack();
        }

        private bool TryAim(out Vector2 heading)
        {
            heading = default;
            if (target == null || !target.IsAvailableForCombat || !motor.Supported)
                return false;

            Vector2 muzzle = MuzzlePosition;
            Vector2 point = targetHull.bounds.center;
            Vector2 delta = point - muzzle;
            if (!presentation.CanTelegraph || point.x < combatZone.x || point.x > combatZone.y || delta.x * Facing <= 0f || Mathf.Abs(delta.y) > verticalAimTolerance ||
                Mathf.Abs(delta.y) > Mathf.Abs(delta.x) * maximumShotSlope || delta.sqrMagnitude > firingRange * firingRange)
                return false;

            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(terrain);
            heading = delta.normalized;
            Physics2D.CircleCast(muzzle, CombatProjectile.Radius, heading, filter, sightHits, delta.magnitude);
            foreach (var hit in sightHits)
                if (hit.collider.GetComponentInParent<DamageReceiver>() == null)
                    return false;
            return true;
        }

        private void TickShot(double now, float elapsed)
        {
            motor.Stop();
            Vector2 heading = default;
            float distance = target != null ? Mathf.Abs(targetHull.bounds.center.x - motor.Position.x) : 0f;
            bool tooClose = distance < minimumSafetyDistance || (!retreating && distance < retreatDistance);
            if (!fired && (tooClose || !TryAim(out heading)))
            {
                Wait();
                return;
            }

            if (State == GunnerState.Aim)
            {
                if (elapsed >= stateDuration)
                    Enter(GunnerState.Shoot, shootDuration);
                return;
            }

            if (!fired && elapsed >= shootDuration * shotFrame)
            {
                Vector2 muzzle = MuzzlePosition;
                CombatProjectile.Spawn("Gunner Bullet", this, muzzle, heading, projectileSpeed, firingRange,
                    shotDamage, reflectionRange, terrain, bulletSprite);
                presentation.Flash(muzzle, bulletSprite);
                ShipAudio.Play(ShipCue.Shot, this);
                fired = true;
                ShotsFired++;
                reloadUntil = enteredAt + shootDuration + reloadDuration;
                encounter?.Release(this);
            }

            if (elapsed >= stateDuration)
                Enter(GunnerState.Reload, (float)(reloadUntil - now));
        }

        private void Face(float direction)
        {
            motor.Face(direction);
            presentation.Face(Facing);
        }

        private void Wait()
        {
            encounter?.Release(this);
            takeoffX = null;
            motor.Stop();
            Enter(GunnerState.Idle);
        }

        private void Enter(GunnerState next, float duration = 0f)
        {
            if (next == State)
                return;

            if (State == GunnerState.GunBash)
            {
                gunBashHitbox.EndAttack();
                encounter?.Release(this);
            }
            if ((State is GunnerState.Aim or GunnerState.Shoot) && next != GunnerState.Shoot)
                encounter?.Release(this);
            if (next == GunnerState.Aim)
                fired = false;

            State = next;
            if (next == GunnerState.GunBash)
                ShipAudio.Play(ShipCue.Punch, this);
            enteredAt = Time.timeAsDouble;
            float deathStart = next == GunnerState.Defeated && presentation.IsProne ? 0.67f : 0f;
            stateDuration = duration * (1f - deathStart);
            if (next == GunnerState.GunBash)
            {
                presentation.SampleGunBash(0f, gunBash.duration * gunBash.impactStart,
                    gunBash.duration * gunBash.impactEnd, stateDuration);
                return;
            }
            presentation.Play(next switch
            {
                GunnerState.Reposition => "Walk",
                GunnerState.Defeated => "Death",
                _ => next.ToString()
            }, next == GunnerState.Knockdown ? knockdownFall : duration, deathStart);
        }

        private void TickDefeat(double now, float elapsed)
        {
            motor.Stop();
            if (elapsed < stateDuration || !jump.HasLanded)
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
