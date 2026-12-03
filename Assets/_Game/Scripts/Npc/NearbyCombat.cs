using System.Collections.Generic;
using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Npc
{
    public sealed class NearbyCombat : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float observationRadius = 6f;
        [SerializeField, Min(0.1f)] private float meleeProximity = 2.5f;
        [SerializeField, Min(0.1f)] private float dangerRadius = 0.85f;
        [SerializeField, Min(0f)] private float dangerReleaseMargin = 0.22f;
        [SerializeField, Min(0.1f)] private float dangerProjectileRadius = 0.85f;
        [SerializeField, Min(0.1f)] private float dangerHeightTolerance = 0.55f;
        [SerializeField, Min(0.01f)] private float projectileLookAhead = 0.14f;
        [SerializeField] private LayerMask terrain = 1;
        private readonly List<Collider2D> nearby = new();
        private readonly List<RaycastHit2D> sightHits = new();
        private LuffyCombat playerCombat;
        private LuffyDefense player;
        private LuffyMotor playerMotor;
        private Collider2D playerHull;
        private float nextProjectileScan;

        public bool HasAvailablePlayer => player != null && player.IsAvailableForCombat;
        public GameObject CurrentThreat { get; private set; }

        private void Start()
        {
            playerCombat = FindAnyObjectByType<LuffyCombat>();
            if (playerCombat != null)
            {
                player = playerCombat.GetComponent<LuffyDefense>();
                playerMotor = playerCombat.GetComponent<LuffyMotor>();
                playerHull = playerCombat.GetComponent<Collider2D>();
            }
        }

        internal bool TryGetGroundedPlayerFeet(out Vector2 feet)
        {
            feet = default;
            if (!HasAvailablePlayer || playerMotor == null || !playerMotor.IsGrounded || playerHull == null)
                return false;
            Bounds bounds = playerHull.bounds;
            feet = new Vector2(bounds.center.x, bounds.min.y);
            return true;
        }

        public void Scan(Vector2 feet, bool alreadyScared, out bool observe, out float playerX,
            out bool danger, out float dangerX)
        {
            Vector2 center = feet + Vector2.up * 0.65f;
            float radius = dangerRadius + (alreadyScared ? dangerReleaseMargin : 0f);
            float nearest = float.PositiveInfinity;
            CurrentThreat = null;
            dangerX = center.x;
            bool activePlayer = HasAvailablePlayer;
            Vector2 playerPosition = activePlayer ? player.ProjectileAimPoint : center;
            playerX = playerPosition.x;
            bool playerNearby = activePlayer && (feet - playerPosition).sqrMagnitude <= observationRadius * observationRadius;
            observe = false;

            var filter = new ContactFilter2D { useTriggers = true };
            Physics2D.OverlapCircle(center, Mathf.Max(meleeProximity, radius), filter, nearby);
            foreach (var collider in nearby)
            {
                var opponent = collider.GetComponentInParent<DamageReceiver>();
                if (opponent == null || opponent.Team != CombatTeam.Pirate || !opponent.CanReceiveDamage)
                    continue;

                if (!collider.isTrigger && Mathf.Abs(collider.bounds.min.y - feet.y) <= dangerHeightTolerance)
                    ConsiderDanger(center, collider.bounds.center, collider.bounds.center, opponent.gameObject,
                        radius, ref nearest, ref dangerX);
                if (opponent.TryGetComponent<AttackHitbox>(out var attack) && attack.IsActive)
                {
                    var area = attack.ActiveArea;
                    var closest = Vector2.Max(area.min, Vector2.Min(area.max, center));
                    ConsiderDanger(center, closest, opponent.ProjectileAimPoint, opponent.gameObject,
                        radius, ref nearest, ref dangerX);
                }
            }

            if (playerNearby)
            {
                if (playerCombat.TryGetComponent<AttackHitbox>(out var hitbox) && hitbox.IsActive)
                {
                    var area = hitbox.ActiveArea;
                    ConsiderDanger(center, Vector2.Max(area.min, Vector2.Min(area.max, center)), playerPosition,
                        player.gameObject, radius, ref nearest, ref dangerX);
                }

                Physics2D.OverlapCircle(playerPosition, meleeProximity, filter, nearby);
                foreach (var collider in nearby)
                {
                    var opponent = collider.GetComponentInParent<DamageReceiver>();
                    if (CombatRules.CanAffect(player.Team, player, opponent) &&
                        (playerCombat.IsAttacking || (opponent.TryGetComponent<AttackHitbox>(out var attack) && attack.IsActive)))
                    {
                        observe = true;
                        break;
                    }
                }
            }

            if (Time.fixedTime >= nextProjectileScan)
            {
                nextProjectileScan = Time.fixedTime + 0.06f;
                foreach (var projectile in FindObjectsByType<CombatProjectile>(FindObjectsSortMode.None))
                {
                    if (projectile.Consumed)
                        continue;

                    Vector2 shot = projectile.transform.position;
                    if (projectile.TryGetApproach(center, projectileLookAhead, out Vector2 closest))
                        ConsiderDanger(center, closest, shot, projectile.gameObject,
                            dangerProjectileRadius + (alreadyScared ? dangerReleaseMargin : 0f),
                            ref nearest, ref dangerX);
                    observe |= playerNearby && HasTerrainSight(center, shot) &&
                        (shot - feet).sqrMagnitude <= observationRadius * observationRadius &&
                        (shot - playerPosition).sqrMagnitude <= meleeProximity * meleeProximity;
                }
            }

            danger = nearest < float.PositiveInfinity;
        }

        private void ConsiderDanger(Vector2 center, Vector2 point, Vector2 source, GameObject threat,
            float radius, ref float nearest, ref float dangerX)
        {
            float distance = (point - center).sqrMagnitude;
            if (distance <= radius * radius && distance < nearest && HasTerrainSight(center, source))
            {
                nearest = distance;
                dangerX = source.x;
                CurrentThreat = threat;
            }
        }

        private bool HasTerrainSight(Vector2 center, Vector2 source)
        {
            Vector2 delta = source - center;
            if (delta.sqrMagnitude < 0.0001f)
                return true;
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(terrain);
            Physics2D.Raycast(center, delta.normalized, filter, sightHits, delta.magnitude);
            foreach (var hit in sightHits)
                if (hit.collider.GetComponentInParent<DamageReceiver>() == null)
                    return false;
            return true;
        }
    }
}
