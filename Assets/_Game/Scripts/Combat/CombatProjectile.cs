using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    public sealed class CombatProjectile : MonoBehaviour
    {
        public const float Radius = 0.045f;

        private readonly List<RaycastHit2D> hits = new();
        private readonly List<RaycastHit2D> sightHits = new();
        private readonly List<Collider2D> candidates = new();
        private DamageReceiver owner;
        private Vector2 direction;
        private float remaining;
        private float maximumRange;
        private CombatTeam team;
        private float speed;
        private float damage;
        private float seekRange;
        private LayerMask surfaceLayers;
        private SpriteRenderer visual;
        private double showAt;

        public CombatTeam Team => team;
        public DamageReceiver Owner => owner;
        public DamageReceiver SelectedTarget { get; private set; }
        public bool Consumed { get; private set; }

        internal bool TryGetApproach(Vector2 point, float lookAhead, out Vector2 closest)
        {
            Vector2 origin = transform.position;
            float ahead = Vector2.Dot(point - origin, direction);
            closest = origin + direction * Mathf.Clamp(ahead, 0f, Mathf.Min(remaining, speed * lookAhead));
            return !Consumed && ahead > 0f;
        }

        public static CombatProjectile Spawn(string name, DamageReceiver source, Vector2 origin, Vector2 heading,
            float speed, float range, float damage, float reflectionRange, LayerMask terrain, Sprite sprite)
        {
            var bullet = new GameObject(name);
            bullet.transform.position = origin;
            var renderer = bullet.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = new Vector2(0.12f, 0.08f);
            renderer.sortingOrder = 2;
            renderer.color = new Color(1f, 0.79f, 0.25f);
            var projectile = bullet.AddComponent<CombatProjectile>();
            projectile.Initialize(source, heading, speed, range, damage, reflectionRange, terrain, renderer);
            return projectile;
        }

        public void Initialize(DamageReceiver source, Vector2 heading, float travelSpeed,
            float range, float hitDamage, float targetRange, LayerMask terrain, SpriteRenderer renderer)
        {
            owner = source;
            direction = heading.normalized;
            speed = travelSpeed;
            remaining = maximumRange = range;
            team = source.Team;
            damage = hitDamage;
            seekRange = targetRange;
            surfaceLayers = terrain;
            visual = renderer;
        }

        private void FixedUpdate()
        {
            if (Consumed)
                return;

            if (visual != null)
                visual.enabled = Time.timeAsDouble >= showAt;

            Vector2 start = transform.position;
            float step = Mathf.Min(remaining, speed * Time.fixedDeltaTime);
            var filter = new ContactFilter2D { useTriggers = true };
            Physics2D.CircleCast(start, Radius, direction, filter, hits, step);
            hits.Sort((left, right) => left.distance.CompareTo(right.distance));
            foreach (var hit in hits)
            {
                var receiver = hit.collider.GetComponentInParent<DamageReceiver>();
                if (receiver != null)
                {
                    if (!CombatRules.CanAffect(Team, owner, receiver))
                        continue;

                    if (receiver is LuffyDefense defense && defense.TryReflectBullet(start))
                    {
                        Reflect(defense, hit.centroid);
                        return;
                    }

                    receiver.ReceiveHit(new AttackHit(damage, Vector2.zero, HitReaction.Stagger, 0.2f));
                    Consume();
                    return;
                }

                if (IsSurface(hit.collider))
                {
                    Consume();
                    return;
                }
            }

            transform.position = start + direction * step;
            remaining -= step;
            if (remaining <= 0f)
                Consume();
        }

        private void Reflect(LuffyDefense player, Vector2 impact)
        {
            owner = player;
            team = player.Team;
            remaining = maximumRange;
            int facing = player.Facing;
            // Leave the reflected projectile at the actual contact, including the crouched pose.
            transform.position = impact;
            SelectedTarget = FindTarget(impact, facing);
            direction = SelectedTarget != null
                ? ((Vector2)SelectedTarget.ProjectileAimPoint - impact).normalized
                : new Vector2(facing, 0f);
            showAt = Time.timeAsDouble + player.ReflectionVisualDuration;
            if (visual != null)
                visual.enabled = false;
        }

        private DamageReceiver FindTarget(Vector2 start, int facing)
        {
            var filter = new ContactFilter2D { useTriggers = true };
            float aimRange = Mathf.Min(seekRange, remaining);
            Physics2D.OverlapCircle(start, aimRange, filter, candidates);
            DamageReceiver best = null;
            float bestDistance = aimRange * aimRange;
            foreach (var candidate in candidates)
            {
                var receiver = candidate.GetComponentInParent<DamageReceiver>();
                if (!CombatRules.CanAffect(Team, owner, receiver))
                    continue;
                var delta = (Vector2)receiver.ProjectileAimPoint - start;
                float distance = delta.sqrMagnitude;
                if (delta.x * facing <= 0f || distance > bestDistance || !HasLineOfSight(start, delta))
                    continue;
                if (best != null && distance == bestDistance && receiver.GetEntityId().CompareTo(best.GetEntityId()) >= 0)
                    continue;

                best = receiver;
                bestDistance = distance;
            }
            return best;
        }

        private bool HasLineOfSight(Vector2 start, Vector2 delta)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(surfaceLayers);
            Physics2D.CircleCast(start, Radius, delta.normalized, filter, sightHits, delta.magnitude);
            foreach (var hit in sightHits)
                if (IsSurface(hit.collider) && hit.collider.GetComponentInParent<DamageReceiver>() == null)
                    return false;
            return true;
        }

        private bool IsSurface(Collider2D collider) =>
            !collider.isTrigger && (surfaceLayers.value & (1 << collider.gameObject.layer)) != 0;

        private void Consume()
        {
            Consumed = true;
            Destroy(gameObject);
        }
    }
}
