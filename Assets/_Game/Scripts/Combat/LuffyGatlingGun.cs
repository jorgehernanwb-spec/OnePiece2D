using System;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Combat
{
    public enum GatlingPhase { Idle, Preparation, Windup, Impact, Recovery }
    public enum GatlingArm { Left, Right }

    [Serializable]
    public sealed class GatlingProfile
    {
        [Min(1)] public int punches = 8;
        [Min(0.02f)] public float preparation = 0.16f;
        [Min(0.02f)] public float windup = 0.06f;
        [Min(0.02f)] public float impact = 0.04f;
        [Min(0.02f)] public float recovery = 0.24f;
        [Min(0.01f)] public float nearReach = 0.35f;
        [Min(0.02f)] public float maximumReach = 1.85f;
        [Min(0.01f)] public float hitHeight = 0.55f;
        public float shoulderHeight = 0.12f;
        [Min(0f)] public float armHeightOffset = 0.08f;
        [Min(0.01f)] public float damage = 5f;

        public bool IsValid => punches > 0 && Positive(preparation) && Positive(windup) && Positive(impact)
            && Positive(recovery) && Positive(nearReach) && Positive(maximumReach) && maximumReach > nearReach
            && Positive(hitHeight) && float.IsFinite(shoulderHeight) && float.IsFinite(armHeightOffset)
            && armHeightOffset >= 0f && Positive(damage);

        public float Duration(GatlingPhase phase) => phase switch
        {
            GatlingPhase.Preparation => preparation,
            GatlingPhase.Windup => windup,
            GatlingPhase.Impact => impact,
            GatlingPhase.Recovery => recovery,
            _ => 0f
        };

        public static GatlingArm ArmForPunch(int punch) => punch % 2 == 1 ? GatlingArm.Left : GatlingArm.Right;

        public Rect ImpactArea(Vector2 origin, int facing, int punch)
        {
            float height = origin.y + shoulderHeight
                + (ArmForPunch(punch) == GatlingArm.Left ? armHeightOffset : -armHeightOffset);
            float nearX = origin.x + nearReach * facing;
            float farX = origin.x + maximumReach * facing;
            return Rect.MinMaxRect(Mathf.Min(nearX, farX), height - hitHeight * 0.5f,
                Mathf.Max(nearX, farX), height + hitHeight * 0.5f);
        }

        private static bool Positive(float value) => float.IsFinite(value) && value > 0f;
    }

    [DefaultExecutionOrder(111)]
    [RequireComponent(typeof(LuffyCombat), typeof(LuffySpecialPowers))]
    public sealed class LuffyGatlingGun : MonoBehaviour
    {
        [SerializeField] private string launchBinding = "<Keyboard>/i";
        [SerializeField] private GatlingProfile profile = new();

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

        public GatlingPhase Phase { get; private set; }
        public int Punch { get; private set; }
        public int PunchCount => profile.punches;
        public int Facing { get; private set; } = 1;
        public GatlingArm Arm => GatlingProfile.ArmForPunch(Mathf.Max(1, Punch));
        public string LaunchBinding => launchBinding;
        public Rect ImpactArea => profile.ImpactArea(body.position, Facing, Mathf.Max(1, Punch));
        public float PhaseProgress => Phase == GatlingPhase.Idle ? 0f
            : Mathf.Clamp01((float)((Time.timeAsDouble - phaseStarted) / (phaseEnds - phaseStarted)));
        public event Action<GatlingPhase> PhaseChanged;

        private void Awake()
        {
            combat = GetComponent<LuffyCombat>();
            motor = GetComponent<LuffyMotor>();
            defense = GetComponent<LuffyDefense>();
            powers = GetComponent<LuffySpecialPowers>();
            hitbox = GetComponent<AttackHitbox>();
            bounds = GetComponent<PrototypeMovementBounds>();
            body = GetComponent<Rigidbody2D>();
            launch = new InputAction("Gatling Gun", InputActionType.Button, launchBinding);
        }

        private void OnEnable()
        {
            launch.performed += QueueLaunch;
            launch.Enable();
            defense.Defeated += StopBurst;
            if (bounds != null)
                bounds.Respawned += StopBurst;
        }

        private void OnDisable()
        {
            launch.performed -= QueueLaunch;
            launch.Disable();
            defense.Defeated -= StopBurst;
            if (bounds != null)
                bounds.Respawned -= StopBurst;
            StopBurst();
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
            if (Phase == GatlingPhase.Idle)
            {
                if (start)
                    TryStart(now);
                return;
            }

            if (!combat.OwnsSpecial(this) || !motor.isActiveAndEnabled || !motor.IsGrounded || !powers.CanLaunch)
            {
                StopBurst();
                return;
            }

            if (now + 0.000001 >= phaseEnds)
                Advance(now);

            if (Phase == GatlingPhase.Impact)
            {
                Rect area = ImpactArea;
                hitbox.SampleArea(hit, area.center, area.size, Facing, HitDelivery.Gatling, frontOnly: true);
            }
        }

        private void TryStart(double now)
        {
            if (!profile.IsValid || !motor.isActiveAndEnabled || !motor.IsGrounded || motor.IsCrouching
                || motor.CrouchRequested || defense.IsRequested || !powers.CanLaunch
                || !powers.Inspect(SpecialPower.GatlingGun).Ready || !combat.TryBeginSpecial(this))
                return;

            if (!powers.TryCommitLaunch(SpecialPower.GatlingGun))
            {
                combat.EndSpecial(this);
                return;
            }

            Facing = motor.FacingDirection;
            hit = new AttackDefinition(profile.impact, 0f, 1f, Vector2.zero, Vector2.zero,
                profile.damage, Vector2.zero, HitReaction.Stagger, 0.10f);
            Enter(GatlingPhase.Preparation, now);
        }

        private void Advance(double now)
        {
            switch (Phase)
            {
                case GatlingPhase.Preparation:
                    Punch = 1;
                    Enter(GatlingPhase.Windup, now);
                    break;
                case GatlingPhase.Windup:
                    hitbox.BeginAttack();
                    Enter(GatlingPhase.Impact, now);
                    break;
                case GatlingPhase.Impact:
                    hitbox.EndAttack();
                    if (Punch == PunchCount)
                        Enter(GatlingPhase.Recovery, now);
                    else
                    {
                        Punch++;
                        Enter(GatlingPhase.Windup, now);
                    }
                    break;
                case GatlingPhase.Recovery:
                    StopBurst();
                    break;
            }
        }

        private void Enter(GatlingPhase phase, double now)
        {
            Phase = phase;
            phaseStarted = now;
            phaseEnds = now + profile.Duration(phase);
            PhaseChanged?.Invoke(phase);
        }

        private void StopBurst()
        {
            requested = false;
            if (Phase == GatlingPhase.Idle)
                return;

            if (combat.OwnsSpecial(this))
            {
                hitbox.EndAttack();
                combat.EndSpecial(this);
            }
            Punch = 0;
            Enter(GatlingPhase.Idle, Time.timeAsDouble);
        }
    }
}
