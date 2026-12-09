using System;
using Game.Combat;
using UnityEngine;

namespace Game.Enemies
{
    public enum AlvidaBossState { Phase1, Phase2Transition, Phase2, Vulnerable, Defeated }

    [RequireComponent(typeof(AlvidaCombat))]
    public sealed class AlvidaBoss : DamageReceiver
    {
        [SerializeField, Min(3f)] private float maximumHealth = 750f;
        [SerializeField, Min(1f)] private float vulnerableHealth = 1f;
        [SerializeField, Min(0.01f)] private float phase2TransitionSeconds = 0.6f;
        [SerializeField, Range(0.5f, 1f)] private float phase2HeavyRecoveryScale = 0.8f;

        private AlvidaCombat combat;
        private double transitionEnds;

        public override CombatTeam Team => CombatTeam.Pirate;
        public override bool CanReceiveDamage => base.CanReceiveDamage && State != AlvidaBossState.Defeated;
        public float MaximumHealth => Mathf.Max(3f, maximumHealth);
        public float VulnerableHealth => Mathf.Clamp(vulnerableHealth, 1f, MaximumHealth * 0.5f - 0.5f);
        public float Health { get; private set; }
        public AlvidaBossState State { get; private set; }
        public event Action<AlvidaBossState> StateChanged;
        public event Action Defeated;
        internal event Action Damaged;

        private void Awake()
        {
            combat = GetComponent<AlvidaCombat>();
            Health = MaximumHealth;
        }

        public override void ReceiveHit(AttackHit hit)
        {
            if (!CanReceiveDamage || !float.IsFinite(hit.Damage) || hit.Damage <= 0f)
                return;

            if (State == AlvidaBossState.Vulnerable)
            {
                if (hit.Delivery == HitDelivery.Bazooka)
                {
                    Health = 0f;
                    Enter(AlvidaBossState.Defeated);
                    Defeated?.Invoke();
                }
                return;
            }

            float previousHealth = Health;
            Health = Mathf.Max(VulnerableHealth, Health - hit.Damage);
            if (Health <= VulnerableHealth)
            {
                Enter(AlvidaBossState.Vulnerable);
            }
            else if (State == AlvidaBossState.Phase1 && Health < MaximumHealth * 0.5f)
            {
                transitionEnds = Time.timeAsDouble + phase2TransitionSeconds;
                Enter(AlvidaBossState.Phase2Transition);
            }
            else if (Health < previousHealth)
            {
                Damaged?.Invoke();
            }
        }

        private void FixedUpdate()
        {
            if (State == AlvidaBossState.Phase2Transition && Time.fixedTimeAsDouble >= transitionEnds)
                Enter(AlvidaBossState.Phase2);
        }

        internal float RecoveryDuration(AlvidaAttack attack, float original) =>
            State == AlvidaBossState.Phase2 && attack != AlvidaAttack.Sweep
                ? original * phase2HeavyRecoveryScale : original;

        public void ResetEncounter()
        {
            Health = MaximumHealth;
            transitionEnds = 0;
            bool stateChanged = State != AlvidaBossState.Phase1;
            State = AlvidaBossState.Phase1;
            combat.ResetSequence();
            if (stateChanged)
                StateChanged?.Invoke(State);
        }

        private void Enter(AlvidaBossState state)
        {
            State = state;
            combat.SetEncounterPaused(state != AlvidaBossState.Phase2);
            StateChanged?.Invoke(state);
        }
    }
}
