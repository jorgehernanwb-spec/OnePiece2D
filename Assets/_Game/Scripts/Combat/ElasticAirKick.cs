using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    public sealed class ElasticAirKick : MonoBehaviour
    {
        // Measurements of the existing impact frame at 192 PPU, relative to Visual.
        public const float PixelsPerUnit = 192f;
        public const float VisualBaseY = -0.9f;
        public const float LegTop = (172f - 100f) / PixelsPerUnit;
        public const float FootHeight = (90f - 52f) / PixelsPerUnit;
        public const float FootCenterX = (222f - 160f) / PixelsPerUnit;

        [SerializeField, Min(0.1f)] private float maximumReach = 1.85f;
        [SerializeField] private LayerMask surfaceLayers = ~0;

        private readonly List<RaycastHit2D> surfaces = new();
        private Rigidbody2D body;

        public bool IsExtended { get; private set; }
        public float Reach { get; private set; }
        public float ToeY { get; private set; }
        public bool HasSurface { get; private set; }

        private void Awake() => body = GetComponent<Rigidbody2D>();

        public static float LimitReach(float maximum, float? surfaceDistance) =>
            Mathf.Clamp(surfaceDistance ?? maximum, 0f, maximum);

        public void Sample(AttackHitbox hitbox, AttackDefinition definition, int facing, float progress)
        {
            IsExtended = definition.IsImpact(progress);
            if (!IsExtended)
            {
                hitbox.EndAttack();
                return;
            }

            var knee = body.position + new Vector2(0f, VisualBaseY + LegTop);
            float halfFootWidth = definition.size.x * 0.5f;
            float outerEdge = Mathf.Max(0f, FootCenterX + halfFootWidth);
            float innerEdge = Mathf.Min(0f, FootCenterX - halfFootWidth);
            var castCenter = knee + new Vector2((outerEdge + innerEdge) * 0.5f * facing, 0f);
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(surfaceLayers);
            const float castHeight = 0.01f;
            Physics2D.BoxCast(castCenter, new Vector2(outerEdge - innerEdge, castHeight),
                0f, Vector2.down, filter, surfaces, maximumReach);

            float? nearest = null;
            foreach (var hit in surfaces)
            {
                if (hit.collider.attachedRigidbody == body || hit.collider.transform.IsChildOf(transform))
                    continue;
                if (!nearest.HasValue || hit.distance < nearest.Value)
                    nearest = hit.distance;
            }

            HasSurface = nearest.HasValue;
            Reach = LimitReach(maximumReach, nearest + castHeight * 0.5f);
            ToeY = knee.y - Reach;

            float hitHeight = Mathf.Min(definition.size.y, Reach);
            var center = new Vector2(knee.x + FootCenterX * facing, ToeY + hitHeight * 0.5f);
            hitbox.SampleArea(definition, center, new Vector2(definition.size.x, hitHeight), facing, HitDelivery.ElasticAirKick);
        }

        public float GetRenderedReach(float visualBaseY)
        {
            return HasSurface ? LimitReach(maximumReach, visualBaseY + LegTop - ToeY) : Reach;
        }

        public void ResetExtension()
        {
            IsExtended = false;
            HasSurface = false;
            Reach = 0f;
        }
    }
}
