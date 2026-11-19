using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    public sealed class AttackHitbox : MonoBehaviour
    {
        [SerializeField] private LayerMask targetLayers = ~0;

        private DamageReceiver source;
        private Rigidbody2D sourceBody;
        private readonly HashSet<DamageReceiver> hitTargets = new();
        private readonly List<Collider2D> overlaps = new();

        public bool IsActive { get; private set; }
        public Rect ActiveArea { get; private set; }

        private void Awake()
        {
            source = GetComponentInParent<DamageReceiver>();
            sourceBody = GetComponentInParent<Rigidbody2D>();
        }

        public void BeginAttack()
        {
            hitTargets.Clear();
            IsActive = false;
        }

        public void Sample(AttackDefinition definition, Vector2 origin, int facing, float progress,
            HitDelivery delivery = HitDelivery.Standard)
        {
            IsActive = definition.IsImpact(progress);
            if (!IsActive)
                return;

            var center = origin + new Vector2(definition.offset.x * facing, definition.offset.y);
            SampleArea(definition, center, definition.size, facing, delivery);
        }

        public void SampleArea(AttackDefinition definition, Vector2 center, Vector2 size, int facing,
            HitDelivery delivery = HitDelivery.Standard)
        {
            IsActive = size.x > 0f && size.y > 0f;
            if (!IsActive)
                return;

            ActiveArea = new Rect(center - size * 0.5f, size);
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(targetLayers);
            Physics2D.OverlapBox(center, size, 0f, filter, overlaps);
            foreach (var overlap in overlaps)
            {
                var receiver = overlap.GetComponentInParent<DamageReceiver>();
                if (CombatRules.CanAffect(source != null ? source.Team : null, source, receiver)
                    && hitTargets.Add(receiver))
                    receiver.ReceiveHit(definition.CreateHit(facing, delivery, sourceBody != null ? sourceBody.position : (Vector2)transform.position));
            }
        }

        public void EndAttack() => IsActive = false;
    }
}
