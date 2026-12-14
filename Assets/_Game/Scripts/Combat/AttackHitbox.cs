using System.Collections.Generic;
using UnityEngine;
using Game.Audio;
using Game.Enemies;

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
            HitDelivery delivery = HitDelivery.Standard, bool frontOnly = false)
        {
            IsActive = size.x > 0f && size.y > 0f;
            if (!IsActive)
                return;

            ActiveArea = new Rect(center - size * 0.5f, size);
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(targetLayers);
            Physics2D.OverlapBox(center, size, 0f, filter, overlaps);
            Vector2 origin = sourceBody != null ? sourceBody.position : (Vector2)transform.position;
            foreach (var overlap in overlaps)
            {
                var receiver = overlap.GetComponentInParent<DamageReceiver>();
                if (CombatRules.CanAffect(source != null ? source.Team : null, source, receiver)
                    && (!frontOnly || IsAhead(receiver, overlap.attachedRigidbody, origin.x, facing))
                    && hitTargets.Add(receiver))
                {
                    float previous = ImpactValue(receiver);
                    receiver.ReceiveHit(definition.CreateHit(facing, delivery, origin, SpecialDamage(delivery, receiver)));
                    if (ImpactValue(receiver) < previous)
                        ShipAudio.Play(delivery == HitDelivery.Bazooka ? ShipCue.BazookaHit : ShipCue.Hit, this);
                }
            }
        }

        private static float? SpecialDamage(HitDelivery delivery, DamageReceiver receiver) => (delivery, receiver) switch
        {
            // The toughest common pirate has 320 HP. Gatling applies its value once per punch.
            (HitDelivery.Pistol or HitDelivery.Bazooka, EncounterPirate) => 320f,
            (HitDelivery.Gatling, EncounterPirate) => 40f,
            (HitDelivery.Pistol, AlvidaBoss) => 50f,
            (HitDelivery.Gatling, AlvidaBoss) => 10f,
            (HitDelivery.Bazooka, AlvidaBoss) => 120f,
            _ => null
        };

        private static float ImpactValue(DamageReceiver receiver) => receiver switch
        {
            AlvidaBoss alvida => alvida.Health,
            EncounterPirate pirate => pirate.Health,
            TrainingTarget target => target.Health,
            TrainingPirate target => -target.DamageReceived,
            _ => 0f
        };

        private static bool IsAhead(DamageReceiver receiver, Rigidbody2D body, float originX, int facing)
        {
            float targetX = body != null && body.gameObject == receiver.gameObject
                ? body.position.x : receiver.ProjectileAimPoint.x;
            return (targetX - originX) * facing > 0f;
        }

        public void EndAttack() => IsActive = false;
    }
}
