using System;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Combat
{
    public enum PistolPhase { Idle, Preparation, Extension, Impact, Retraction, Recovery }

    [Serializable]
    public sealed class PistolProfile
    {
        [Min(0.02f)] public float preparation = 0.18f;
        [Min(0.02f)] public float extension = 0.10f;
        [Min(0.02f)] public float impact = 0.10f;
        [Min(0.02f)] public float retraction = 0.14f;
        [Min(0.02f)] public float recovery = 0.20f;
        [Min(0.05f)] public float restingReach = 0.48f;
        [Min(0f)] public float pullback = 0.32f;
        [Min(0.1f)] public float maximumReach = 3.2f;
        public float shoulderHeight = 0.18f;
        [Min(0.01f)] public float hitHeight = 0.60f;
        [Min(0.01f)] public float damage = 22f;
        [Min(0f)] public float push = 0.18f;

        public bool IsValid => maximumReach > restingReach && restingReach > 0f && hitHeight > 0f
            && float.IsFinite(damage) && damage > 0f && preparation > 0f && extension > 0f
            && impact > 0f && retraction > 0f && recovery > 0f;

        public float Duration(PistolPhase phase) => phase switch
        {
            PistolPhase.Preparation => preparation,
            PistolPhase.Extension => extension,
            PistolPhase.Impact => impact,
            PistolPhase.Retraction => retraction,
            PistolPhase.Recovery => recovery,
            _ => 0f
        };

        public float FistReach(PistolPhase phase, float progress)
        {
            float drawnBack = restingReach - pullback;
            return phase switch
            {
                PistolPhase.Preparation => Mathf.Lerp(restingReach, drawnBack, progress),
                PistolPhase.Extension => Mathf.Lerp(drawnBack, maximumReach, progress),
                PistolPhase.Impact => maximumReach,
                PistolPhase.Retraction => Mathf.Lerp(maximumReach, restingReach, progress),
                _ => restingReach
            };
        }

        public Rect ImpactArea(Vector2 shoulder, int facing)
        {
            float nearX = shoulder.x + restingReach * facing;
            float farX = shoulder.x + maximumReach * facing;
            return Rect.MinMaxRect(Mathf.Min(nearX, farX), shoulder.y - hitHeight * 0.5f,
                Mathf.Max(nearX, farX), shoulder.y + hitHeight * 0.5f);
        }
    }

    [DefaultExecutionOrder(110)]
    [RequireComponent(typeof(LuffyCombat), typeof(LuffySpecialPowers))]
    public sealed class LuffyPistol : MonoBehaviour
    {
        [SerializeField] private string launchBinding = "<Keyboard>/l";
        [SerializeField] private PistolProfile profile = new();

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

        public PistolPhase Phase { get; private set; }
        public int Facing { get; private set; } = 1;
        public string LaunchBinding => launchBinding;
        public Vector2 Shoulder => body.position + Vector2.up * profile.shoulderHeight;
        public Rect ImpactArea => profile.ImpactArea(Shoulder, Facing);
        public float PhaseProgress => Phase == PistolPhase.Idle ? 0f
            : Mathf.Clamp01((float)((Time.timeAsDouble - phaseStarted) / (phaseEnds - phaseStarted)));
        public Vector2 Fist => Shoulder + Vector2.right * Facing * profile.FistReach(Phase, PhaseProgress);
        public event Action<PistolPhase> PhaseChanged;

        private void Awake()
        {
            combat = GetComponent<LuffyCombat>();
            motor = GetComponent<LuffyMotor>();
            defense = GetComponent<LuffyDefense>();
            powers = GetComponent<LuffySpecialPowers>();
            hitbox = GetComponent<AttackHitbox>();
            body = GetComponent<Rigidbody2D>();
            bounds = GetComponent<PrototypeMovementBounds>();
            launch = new InputAction("Pistol", InputActionType.Button, launchBinding);
        }

        private void OnEnable()
        {
            launch.performed += QueueLaunch;
            launch.Enable();
            defense.Defeated += Cancel;
            if (bounds != null)
                bounds.Respawned += Cancel;
        }

        private void OnDisable()
        {
            launch.performed -= QueueLaunch;
            launch.Disable();
            defense.Defeated -= Cancel;
            if (bounds != null)
                bounds.Respawned -= Cancel;
            Cancel();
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
            if (Phase == PistolPhase.Idle)
            {
                if (start)
                    TryStart(now);
                return;
            }

            if (!combat.OwnsSpecial(this) || !motor.isActiveAndEnabled || !motor.IsGrounded || !powers.CanLaunch)
            {
                Cancel();
                return;
            }

            if (now + 0.000001 >= phaseEnds)
            {
                if (Phase == PistolPhase.Recovery)
                {
                    Cancel();
                    return;
                }
                Enter(Phase + 1, now);
            }

            if (Phase == PistolPhase.Impact)
            {
                Rect area = ImpactArea;
                hitbox.SampleArea(hit, area.center, area.size, Facing, HitDelivery.Pistol, frontOnly: true);
            }
        }

        private void TryStart(double now)
        {
            if (!profile.IsValid || !motor.isActiveAndEnabled || !motor.IsGrounded || motor.IsCrouching
                || motor.CrouchRequested || defense.IsRequested || !powers.CanLaunch
                || !powers.Inspect(SpecialPower.Pistol).Ready || !combat.TryBeginSpecial(this))
                return;

            if (!powers.TryCommitLaunch(SpecialPower.Pistol))
            {
                combat.EndSpecial(this);
                return;
            }

            Facing = motor.FacingDirection;
            hit = new AttackDefinition(profile.impact, 0f, 1f, Vector2.zero, Vector2.zero,
                profile.damage, new Vector2(profile.push, 0f), HitReaction.Stagger, 0.25f);
            hitbox.BeginAttack();
            Enter(PistolPhase.Preparation, now);
        }

        private void Enter(PistolPhase phase, double now)
        {
            if (phase == PistolPhase.Retraction)
                hitbox.EndAttack();
            Phase = phase;
            phaseStarted = now;
            phaseEnds = now + profile.Duration(phase);
            PhaseChanged?.Invoke(phase);
        }

        private void Cancel()
        {
            requested = false;
            if (Phase == PistolPhase.Idle)
                return;

            if (combat.OwnsSpecial(this))
            {
                hitbox.EndAttack();
                combat.EndSpecial(this);
            }
            Enter(PistolPhase.Idle, Time.timeAsDouble);
        }
    }
}
