using Game.Combat;
using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(AttackHitbox))]
    public sealed class SwordsmanSword : MonoBehaviour
    {
        [SerializeField, Min(0.05f)] private float recovery = 0.56f;
        [SerializeField, Min(0.05f)] private float interruptedRecovery = 0.32f;
        [SerializeField, Min(0f)] private float lateWindupBrace = 0.08f;
        [SerializeField, Min(0f)] private float lightHitDamage = 8f;
        [SerializeField] private AttackDefinition horizontal = new(0.56f, 0.16f / 0.56f, 0.36f / 0.56f,
            new Vector2(0.73f, 0.02f), new Vector2(1.12f, 0.75f), 18f,
            Vector2.zero, HitReaction.Stagger, 0.20f);

        private AttackHitbox hitbox;
        private double nextAttack;
        private bool bracedThisSwing;
        private float ImpactStart => horizontal.duration * horizontal.impactStart;

        public float Duration => horizontal.duration;
        public bool IsActive => hitbox.IsActive;
        public int AttacksStarted { get; private set; }

        private void Awake() => hitbox = GetComponent<AttackHitbox>();

        public bool IsReady(double now) => now >= nextAttack;

        public void Begin(double now)
        {
            bracedThisSwing = false;
            hitbox.BeginAttack();
            nextAttack = now + Duration + recovery;
            AttacksStarted++;
        }

        internal bool TryBrace(AttackHit hit, float elapsed)
        {
            float untilImpact = ImpactStart - elapsed;
            if (bracedThisSwing || untilImpact <= 0f || untilImpact > lateWindupBrace
                || hit.Reaction != HitReaction.Stagger || hit.Damage > lightHitDamage)
                return false;

            bracedThisSwing = true;
            return true;
        }

        internal void Interrupt(double now, float elapsed)
        {
            if (elapsed < ImpactStart)
                nextAttack = now + interruptedRecovery;
        }

        public void Tick(float elapsed, SwordsmanMotor motor, DamageReceiver target)
        {
            if (target != null && target.CanReceiveDamage && motor.HasSight(target.ProjectileAimPoint))
                hitbox.Sample(horizontal, motor.Position, motor.Facing, elapsed / Duration, HitDelivery.Sword);
            else
                End();
        }

        public void End() => hitbox.EndAttack();
    }
}
