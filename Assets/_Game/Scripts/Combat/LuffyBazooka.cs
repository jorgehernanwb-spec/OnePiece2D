using System;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Combat
{
    public enum BazookaPhase { Idle, Preparation, Extension, Impact, Retraction, Recovery }

    [Serializable]
    public sealed class BazookaProfile
    {
        [Min(0.02f)] public float preparation = 0.50f;
        [Min(0.02f)] public float extension = 0.08f;
        [Min(0.04f)] public float active = 0.15f;
        [Min(0.02f)] public float retraction = 0.20f;
        [Min(0.02f)] public float recovery = 0.30f;
        [Min(0.01f)] public float nearReach = 0.45f;
        [Min(0.02f)] public float maximumReach = 3f;
        [Min(0f)] public float pullback = 0.65f;
        public float shoulderHeight = 0.16f;
        [Min(0.01f)] public float hitHeight = 0.82f;
        [Min(0.01f)] public float damage = 65f;
        [Range(0f, 0.35f)] public float push = 0.24f;

        public bool IsValid => Positive(preparation) && Positive(extension) && Positive(active) && extension < active
            && Positive(retraction) && Positive(recovery) && Positive(nearReach) && Positive(maximumReach)
            && maximumReach > nearReach && float.IsFinite(pullback) && pullback >= 0f
            && float.IsFinite(shoulderHeight) && Positive(hitHeight) && Positive(damage) && float.IsFinite(push);

        public float FistReach(BazookaPhase phase, float progress) => phase switch
        {
            BazookaPhase.Preparation => Mathf.Lerp(nearReach, nearReach - pullback, progress),
            BazookaPhase.Extension => Mathf.Lerp(nearReach - pullback, maximumReach, progress),
            BazookaPhase.Impact => maximumReach,
            BazookaPhase.Retraction => Mathf.Lerp(maximumReach, nearReach, progress),
            _ => nearReach
        };

        public Rect ImpactArea(Vector2 shoulder, int facing, float reach)
        {
            float nearX = shoulder.x + nearReach * facing;
            float tip = shoulder.x + Mathf.Clamp(reach, nearReach, maximumReach) * facing;
            return Rect.MinMaxRect(Mathf.Min(nearX, tip), shoulder.y - hitHeight * 0.5f,
                Mathf.Max(nearX, tip), shoulder.y + hitHeight * 0.5f);
        }

        private static bool Positive(float value) => float.IsFinite(value) && value > 0f;
    }

    [DefaultExecutionOrder(112)]
    [RequireComponent(typeof(LuffyCombat), typeof(LuffySpecialPowers))]
    public sealed class LuffyBazooka : MonoBehaviour
    {
        [SerializeField] private string launchBinding = "<Keyboard>/u";
        [SerializeField] private BazookaProfile profile = new();

        private LuffyCombat combat;
        private LuffyMotor motor;
        private LuffyDefense defense;
        private LuffySpecialPowers powers;
        private AttackHitbox hitbox;
        private PrototypeMovementBounds bounds;
        private Rigidbody2D body;
        private InputAction launch;
        private AttackDefinition hit;
        private bool requested;
        private double phaseStarted;
        private double phaseEnds;
        private double activeEnds;

        public BazookaPhase Phase { get; private set; }
        public int Facing { get; private set; } = 1;
        public string LaunchBinding => launchBinding;
        public Vector2 Shoulder => body.position + Vector2.up * profile.shoulderHeight;
        public float PhaseProgress => ProgressAt(Time.timeAsDouble);
        public Vector2 Fist => Shoulder + Vector2.right * Facing * profile.FistReach(Phase, PhaseProgress);
        public Rect ImpactArea => profile.ImpactArea(Shoulder, Facing, profile.FistReach(Phase, PhaseProgress));
        public event Action<BazookaPhase> PhaseChanged;

        private void Awake()
        {
            combat = GetComponent<LuffyCombat>();
            motor = GetComponent<LuffyMotor>();
            defense = GetComponent<LuffyDefense>();
            powers = GetComponent<LuffySpecialPowers>();
            hitbox = GetComponent<AttackHitbox>();
            bounds = GetComponent<PrototypeMovementBounds>();
            body = GetComponent<Rigidbody2D>();
            launch = new InputAction("Bazooka", InputActionType.Button, launchBinding);
        }

        private void OnEnable()
        {
            launch.performed += QueueLaunch;
            launch.Enable();
            defense.Defeated += Finish;
            if (bounds != null)
                bounds.Respawned += Finish;
        }

        private void OnDisable()
        {
            launch.performed -= QueueLaunch;
            launch.Disable();
            defense.Defeated -= Finish;
            if (bounds != null)
                bounds.Respawned -= Finish;
            Finish();
        }

        private void OnDestroy() => launch?.Dispose();

        private void QueueLaunch(InputAction.CallbackContext _)
        {
            if (!ShipMenus.IsPaused)
                requested = true;
        }

        private void FixedUpdate()
        {
            bool start = requested;
            requested = false;
            double now = Time.fixedTimeAsDouble;
            if (Phase == BazookaPhase.Idle)
            {
                if (start)
                    TryStart(now);
                return;
            }

            if (!combat.OwnsSpecial(this) || !motor.isActiveAndEnabled || !motor.IsGrounded || !powers.CanLaunch)
            {
                Finish();
                return;
            }

            if (now + 0.000001 >= phaseEnds)
                Advance(now);

            if (Phase is BazookaPhase.Extension or BazookaPhase.Impact)
            {
                float reach = profile.FistReach(Phase, ProgressAt(now));
                Rect area = profile.ImpactArea(Shoulder, Facing, reach);
                hitbox.SampleArea(hit, area.center, area.size, Facing, HitDelivery.Bazooka, frontOnly: true);
            }
        }

        private void TryStart(double now)
        {
            if (!profile.IsValid || !motor.isActiveAndEnabled || !motor.IsGrounded || motor.IsCrouching
                || motor.CrouchRequested || defense.IsRequested || !powers.CanLaunch
                || !powers.Inspect(SpecialPower.Bazooka).Ready || !combat.TryBeginSpecial(this))
                return;

            if (!powers.TryCommitLaunch(SpecialPower.Bazooka))
            {
                combat.EndSpecial(this);
                return;
            }

            Facing = motor.FacingDirection;
            hit = new AttackDefinition(profile.active, 0f, 1f, Vector2.zero, Vector2.zero,
                profile.damage, new Vector2(Mathf.Clamp(profile.push, 0f, 0.35f), 0f), HitReaction.Knockback, 0.28f);
            Enter(BazookaPhase.Preparation, now, now + profile.preparation);
        }

        private void Advance(double now)
        {
            switch (Phase)
            {
                case BazookaPhase.Preparation:
                    hitbox.BeginAttack();
                    activeEnds = now + profile.active;
                    Enter(BazookaPhase.Extension, now, now + profile.extension);
                    break;
                case BazookaPhase.Extension:
                    Enter(BazookaPhase.Impact, now, Math.Max(activeEnds, now + Time.fixedDeltaTime));
                    break;
                case BazookaPhase.Impact:
                    BeginRetraction(now);
                    break;
                case BazookaPhase.Retraction:
                    Enter(BazookaPhase.Recovery, now, now + profile.recovery);
                    break;
                case BazookaPhase.Recovery:
                    Finish();
                    break;
            }
        }

        private void BeginRetraction(double now)
        {
            hitbox.EndAttack();
            Enter(BazookaPhase.Retraction, now, now + profile.retraction);
        }

        private float ProgressAt(double now) => Phase == BazookaPhase.Idle ? 0f
            : Mathf.Clamp01((float)((now - phaseStarted) / (phaseEnds - phaseStarted)));

        private void Enter(BazookaPhase phase, double now, double end)
        {
            Phase = phase;
            phaseStarted = now;
            phaseEnds = end;
            PhaseChanged?.Invoke(phase);
        }

        private void Finish()
        {
            requested = false;
            if (Phase == BazookaPhase.Idle)
                return;

            if (combat.OwnsSpecial(this))
            {
                hitbox.EndAttack();
                combat.EndSpecial(this);
            }
            double now = Time.timeAsDouble;
            Enter(BazookaPhase.Idle, now, now);
        }
    }
}
