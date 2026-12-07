using System;
using Game.Player;
using UnityEngine;

namespace Game.Combat
{
    [DefaultExecutionOrder(105)]
    [RequireComponent(typeof(LuffyAttackInput), typeof(AttackHitbox), typeof(LuffyMotor))]
    public sealed class LuffyCombat : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float comboWindow = 0.55f;
        [SerializeField, Min(0f)] private float inputBuffer = 0.12f;
        [SerializeField] private AttackDefinition punch = new(0.20f, 0.50f, 0.75f,
            new Vector2(0.70f, 0.04f), new Vector2(0.95f, 0.65f), 8f,
            new Vector2(0.10f, 0f), HitReaction.Stagger, 0.20f);
        [SerializeField] private AttackDefinition kick = new(0.30f, 0.50f, 0.75f,
            new Vector2(0.85f, -0.08f), new Vector2(1.15f, 0.70f), 12f,
            new Vector2(0.20f, 0f), HitReaction.Stagger, 0.25f);
        [SerializeField] private AttackDefinition punchFinisher = new(0.20f, 0.50f, 0.75f,
            new Vector2(0.74f, 0.04f), new Vector2(1f, 0.65f), 14f,
            new Vector2(0.35f, 0f), HitReaction.Stagger, 0.30f);
        [SerializeField] private AttackDefinition extendedPunchFinisher = new(0.20f, 0.50f, 0.75f,
            new Vector2(0.74f, 0.04f), new Vector2(1f, 0.65f), 14f,
            new Vector2(0.25f, 0f), HitReaction.Stagger, 0.55f);
        [SerializeField] private AttackDefinition frontKickFinisher = new(0.30f, 0.50f, 0.75f,
            new Vector2(0.93f, -0.08f), new Vector2(1.25f, 0.70f), 17f,
            new Vector2(1.25f, 0f), HitReaction.Knockback, 0.40f);
        [SerializeField] private AttackDefinition sweep = new(0.30f, 0.40f, 0.80f,
            new Vector2(0.85f, -0.66f), new Vector2(1.30f, 0.42f), 16f,
            new Vector2(0.45f, 0f), HitReaction.Knockdown, 0.55f);
        [SerializeField] private AttackDefinition airKick = new(0.30f, 0.60f, 0.80f,
            new Vector2(0.33f, -1.08f), new Vector2(0.44f, 0.36f), 12f,
            new Vector2(0.35f, -0.35f), HitReaction.Stagger, 0.30f);

        [SerializeField] private AttackDefinition crouchPunch = new(0.20f, 0.50f, 0.75f,
            new Vector2(0.68f, -0.36f), new Vector2(0.86f, 0.40f), 8f,
            new Vector2(0.10f, 0f), HitReaction.Stagger, 0.20f);
        [SerializeField] private AttackDefinition crouchKick = new(0.30f, 0.50f, 0.75f,
            new Vector2(0.78f, -0.65f), new Vector2(1.12f, 0.40f), 12f,
            new Vector2(0.20f, 0f), HitReaction.Stagger, 0.25f);

        private LuffyAttackInput input;
        private AttackHitbox hitbox;
        private LuffyMotor motor;
        private Rigidbody2D body;
        private ElasticAirKick elasticKick;
        private LuffyDefense defense;
        private PrototypeMovementBounds respawn;
        private ComboSequence combo;
        private AttackBuffer buffer;
        private AttackDefinition current;
        private double startedAt;
        private bool alternatePunch;
        private bool airKickSpent;
        private MonoBehaviour specialOwner;

        public event Action<AttackKind, float> AttackStarted;
        public bool IsAttacking => current != null || specialOwner != null;
        internal bool IsBasicAttacking => current != null;
        public int Facing { get; private set; }

        private void Awake()
        {
            input = GetComponent<LuffyAttackInput>();
            hitbox = GetComponent<AttackHitbox>();
            motor = GetComponent<LuffyMotor>();
            body = GetComponent<Rigidbody2D>();
            elasticKick = GetComponent<ElasticAirKick>();
            defense = GetComponent<LuffyDefense>();
            respawn = GetComponent<PrototypeMovementBounds>();
        }

        private void OnEnable()
        {
            input.Pressed += Queue;
            if (respawn != null)
                respawn.Respawned += ResetCombat;
        }

        private void OnDisable()
        {
            input.Pressed -= Queue;
            if (respawn != null)
                respawn.Respawned -= ResetCombat;
            ResetCombat();
        }

        private void Queue(AttackButton button)
        {
            if (specialOwner == null && (defense == null || !defense.IsRequested))
                buffer.Queue(button, Time.timeAsDouble, inputBuffer);
        }

        internal bool TryBeginSpecial(MonoBehaviour owner)
        {
            if (!isActiveAndEnabled || owner == null || IsAttacking)
                return false;

            specialOwner = owner;
            motor.SpecialActionLocked = true;
            buffer.Clear();
            combo = default;
            return true;
        }

        internal bool OwnsSpecial(MonoBehaviour owner) => specialOwner == owner;

        internal void EndSpecial(MonoBehaviour owner)
        {
            if (!OwnsSpecial(owner))
                return;

            specialOwner = null;
            motor.SpecialActionLocked = false;
        }

        private void FixedUpdate()
        {
            double now = Time.fixedTimeAsDouble;
            if (motor.IsGrounded)
                airKickSpent = false;
            if (specialOwner != null)
                return;

            if (current != null && now - startedAt >= current.duration)
            {
                current = null;
                motor.HoldCrouchForAttack = false;
                hitbox.EndAttack();
                elasticKick?.ResetExtension();
            }

            if (defense != null && defense.IsRequested)
                buffer.Clear();
            if (current == null && buffer.TryPeek(now, out var button))
                TryStart(button, now);

            if (current == null)
                return;

            float progress = (float)((now - startedAt) / current.duration);
            if (current == airKick && elasticKick != null)
                elasticKick.Sample(hitbox, current, Facing, progress);
            else
                hitbox.Sample(current, body.position, Facing, progress);
        }

        private void TryStart(AttackButton button, double now)
        {
            if (!motor.IsGrounded)
            {
                combo = default;
                if (button == AttackButton.Kick)
                {
                    buffer.Clear();
                    if (!airKickSpent)
                    {
                        airKickSpent = true;
                        StartAttack(AttackKind.AirKick, airKick, now);
                    }
                }

                return;
            }

            if (motor.CrouchRequested)
            {
                buffer.Clear();
                bool punchInput = button == AttackButton.Punch;
                motor.HoldCrouchForAttack = true;
                StartAttack(punchInput ? AttackKind.CrouchPunch : AttackKind.CrouchKick,
                    punchInput ? crouchPunch : crouchKick, now);
                return;
            }

            buffer.Clear();
            var finisher = combo.Advance(button, now, comboWindow);
            if (button == AttackButton.Punch)
            {
                var definition = finisher switch
                {
                    ComboFinisher.Punch => punchFinisher,
                    ComboFinisher.ExtendedPunch => extendedPunchFinisher,
                    _ => punch,
                };
                StartAttack(alternatePunch ? AttackKind.PunchB : AttackKind.PunchA, definition, now);
                alternatePunch = !alternatePunch;
            }
            else if (finisher == ComboFinisher.Sweep)
            {
                StartAttack(AttackKind.Sweep, sweep, now);
            }
            else
            {
                StartAttack(AttackKind.Kick, finisher == ComboFinisher.FrontKick ? frontKickFinisher : kick, now);
            }
        }

        private void StartAttack(AttackKind kind, AttackDefinition definition, double now)
        {
            current = definition;
            startedAt = now;
            Facing = motor.FacingDirection;
            hitbox.BeginAttack();
            AttackStarted?.Invoke(kind, definition.duration);
        }

        private void ResetCombat()
        {
            specialOwner = null;
            motor.SpecialActionLocked = false;
            current = null;
            buffer.Clear();
            combo = default;
            airKickSpent = false;
            alternatePunch = false;
            motor.HoldCrouchForAttack = false;
            hitbox.EndAttack();
            elasticKick?.ResetExtension();
        }
    }
}
