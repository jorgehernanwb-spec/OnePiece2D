using System;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

using Game.Audio;

namespace Game.Combat
{
    public enum MeleeKind { Punch, Sword }
    public enum DefenseImpact { None, Direct, Blocked, Rear, Broken }

    public sealed class LuffyDefense : DamageReceiver
    {
        [SerializeField, Min(1)] private float maximumStamina = 100f;
        [SerializeField, Min(0)] private float punchCost = 20f;
        [SerializeField, Min(0)] private float swordCost = 25f;
        [SerializeField, Min(0)] private float bulletCost = 30f;
        [SerializeField, Min(0)] private float recoveryPerSecond = 20f;
        [SerializeField, Min(0)] private float recoveryDelay = 1f;
        [SerializeField, Min(0)] private float breakDuration = 1f;
        [SerializeField, Range(0, 1)] private float punchDamageFraction = 0.15f;
        [SerializeField, Range(0, 1)] private float swordDamageFraction = 0.35f;
        [SerializeField, Min(0.01f)] private float reflectionVisualDuration = 0.26f;
        [SerializeField, Min(1)] private float maximumHealth = 100f;

        private InputAction guard;
        private LuffyMotor motor;
        private LuffyCombat combat;
        private GuardMeter meter;
        private double reflectionUntil;
        private double invulnerableUntil;
        private double hitFeedbackUntil;
        private Rigidbody2D body;

        public override CombatTeam Team => CombatTeam.Player;
        public float Stamina => meter.Value;
        internal GuardMeter Guard => meter;
        public float MaximumStamina => meter.Maximum;
        public float Health { get; private set; }
        public float MaximumHealth => maximumHealth;
        public bool IsDefeated => Health <= 0f;
        public bool IsRecovering { get; private set; }
        public bool IsAvailableForCombat => !IsDefeated && !IsRecovering;
        public bool IsInvulnerable => Time.timeAsDouble < invulnerableUntil;
        public override bool CanReceiveDamage => base.CanReceiveDamage && IsAvailableForCombat && !IsInvulnerable;
        public event Action Defeated;
        public event Action BulletReflected;
        public DefenseImpact LastImpact { get; private set; }
        public bool IsRecentlyHit => Time.timeAsDouble < hitFeedbackUntil;
        public float LastDamage { get; private set; }
        public bool IsBroken => meter.IsBroken(Time.timeAsDouble);
        public bool IsRequested => IsAvailableForCombat && guard.IsPressed() && motor.IsGrounded;
        public bool IsGuarding => IsRequested && !combat.IsAttacking && meter.CanGuard(Time.timeAsDouble);
        public int ReflectionSequence { get; private set; }
        public bool IsReflecting => !IsDefeated && Time.timeAsDouble < reflectionUntil;
        public float ReflectionVisualDuration => reflectionVisualDuration;
        public int Facing => motor.FacingDirection;

        private void Awake()
        {
            motor = GetComponent<LuffyMotor>();
            body = GetComponent<Rigidbody2D>();
            combat = GetComponent<LuffyCombat>();
            guard = InputSystem.actions.FindAction("Player/Guard", throwIfNotFound: true);
            meter = new GuardMeter(maximumStamina);
            Health = maximumHealth;
            if (TryGetComponent<PrototypeRun>(out var run) && run.TryRestoreDefense(out float health, out var state))
            {
                Health = health;
                meter = state;
            }
        }

        private void Update()
        {
            if (!ShipMenus.IsPaused && IsAvailableForCombat)
                meter.Tick(Time.timeAsDouble, Time.deltaTime, guard.IsPressed(), recoveryDelay, recoveryPerSecond);
        }

        public void RestoreForReveal()
        {
            meter = new GuardMeter(maximumStamina);
            Health = maximumHealth;
            reflectionUntil = 0;
            hitFeedbackUntil = 0;
            LastImpact = DefenseImpact.None;
            LastDamage = 0f;
            IsRecovering = true;
            invulnerableUntil = 0;
        }

        public void BeginRespawnProtection(float protectionSeconds)
        {
            IsRecovering = false;
            invulnerableUntil = Time.timeAsDouble + protectionSeconds;
        }

        public override void ReceiveHit(AttackHit hit)
        {
            if (hit.Delivery == HitDelivery.PiratePunch)
            {
                if (!CanReceiveDamage)
                    return;

                ReceiveMelee(hit.Damage, MeleeKind.Punch, hit.SourcePosition);
                if (!IsDefeated && LastImpact != DefenseImpact.Blocked)
                {
                    hitFeedbackUntil = Math.Max(hitFeedbackUntil, Time.timeAsDouble + hit.ReactionDuration);
                    motor.ApplyPunchPush(hit.Push.x, hit.ReactionDuration);
                }
            }
            else if (hit.Delivery == HitDelivery.Sword)
                ReceiveMelee(hit.Damage, MeleeKind.Sword, hit.SourcePosition);
            else
                ApplyDamage(hit.Damage, IsBroken ? DefenseImpact.Broken : DefenseImpact.Direct);
        }

        public void ReceiveMelee(float damage, MeleeKind kind, Vector2 source)
        {
            if (!CanReceiveDamage)
                return;

            DefenseImpact impact = IsBroken ? DefenseImpact.Broken : DefenseImpact.Direct;
            if (IsRequested && !IsFront(source))
                impact = DefenseImpact.Rear;

            if (BlocksFrom(source))
            {
                bool sword = kind == MeleeKind.Sword;
                meter.Spend(sword ? swordCost : punchCost, Time.timeAsDouble, breakDuration);
                damage *= sword ? swordDamageFraction : punchDamageFraction;
                impact = IsBroken ? DefenseImpact.Broken : DefenseImpact.Blocked;
            }
            ApplyDamage(damage, impact);
        }

        public bool TryReflectBullet(Vector2 source)
        {
            if (!CanReceiveDamage || !BlocksFrom(source) || !meter.Spend(bulletCost, Time.timeAsDouble, breakDuration))
                return false;

            ReflectionSequence++;
            reflectionUntil = Time.timeAsDouble + reflectionVisualDuration;
            BulletReflected?.Invoke();
            return true;
        }

        private bool BlocksFrom(Vector2 source) =>
            IsGuarding && IsFront(source);

        private bool IsFront(Vector2 source) => (source.x - body.position.x) * Facing > 0f;

        private void ApplyDamage(float damage, DefenseImpact impact)
        {
            if (!CanReceiveDamage)
                return;

            LastDamage = damage;
            LastImpact = impact;
            hitFeedbackUntil = Time.timeAsDouble + 0.16;
            Health = Mathf.Max(0f, Health - damage);
            ShipAudio.Play(impact == DefenseImpact.Blocked ? ShipCue.Guard : ShipCue.Hurt, this);
            if (IsDefeated)
                Defeated?.Invoke();
        }
    }
}
