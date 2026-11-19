using Game.Combat;
using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(AttackHitbox))]
    public sealed class SwordsmanSword : MonoBehaviour
    {
        [SerializeField, Min(0.05f)] private float recovery = 0.70f;
        [SerializeField] private AttackDefinition horizontal = new(0.60f, 2f / 6f, 4f / 6f,
            new Vector2(0.73f, 0.02f), new Vector2(1.12f, 0.75f), 18f,
            Vector2.zero, HitReaction.Stagger, 0.20f);

        private AttackHitbox hitbox;
        private double nextAttack;

        public float Duration => horizontal.duration;
        public bool IsActive => hitbox.IsActive;
        public int AttacksStarted { get; private set; }

        private void Awake() => hitbox = GetComponent<AttackHitbox>();

        public bool IsReady(double now) => now >= nextAttack;

        public void Begin(double now)
        {
            hitbox.BeginAttack();
            nextAttack = now + Duration + recovery;
            AttacksStarted++;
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
