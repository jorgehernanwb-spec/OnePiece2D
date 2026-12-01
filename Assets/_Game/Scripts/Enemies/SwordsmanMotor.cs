using System.Collections.Generic;
using Game.Combat;
using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class SwordsmanMotor : MonoBehaviour
    {
        [SerializeField, Min(0)] private float walkSpeed = 2.35f;
        [SerializeField, Min(0)] private float maximumReactionSpeed = 4f;
        [SerializeField] private LayerMask terrain = ~0;

        private Rigidbody2D body;
        private BoxCollider2D hull;
        private readonly List<RaycastHit2D> hits = new();
        private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];

        public Vector2 Position => body.position;
        public int Facing { get; private set; } = 1;
        public bool Supported
        {
            get
            {
                int count = hull.GetContacts(contacts);
                for (int i = 0; i < count; i++)
                    if (contacts[i].normal.y >= 0.65f)
                        return true;
                return false;
            }
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            hull = GetComponent<BoxCollider2D>();
        }

        public void IgnoreActor(DamageReceiver actor)
        {
            foreach (var collider in actor.GetComponentsInChildren<Collider2D>())
                Physics2D.IgnoreCollision(hull, collider);
        }

        public void Face(float horizontal)
        {
            if (Mathf.Abs(horizontal) > 0.02f)
                Facing = horizontal > 0f ? 1 : -1;
        }

        public bool Chase(float factor = 1f) => Move(walkSpeed * Facing * factor);

        internal bool WalkTowards(float x, float factor)
        {
            float delta = x - Position.x;
            return Move(Mathf.Clamp(delta / Time.fixedDeltaTime, -walkSpeed * factor, walkSpeed * factor),
                checkFullHeight: true);
        }

        internal bool CanWalkTo(float x)
        {
            var bounds = hull.bounds;
            float dx = x - Position.x;
            float direction = Mathf.Sign(dx);
            Vector2 start = bounds.center;
            if (HasSideObstacle(start, bounds.size, direction, Mathf.Abs(dx)))
                return false;

            float leadingEdge = bounds.extents.x * direction;
            int steps = Mathf.CeilToInt(Mathf.Abs(dx) / 0.15f);
            for (int i = 1; i <= steps; i++)
            {
                float sample = start.x + leadingEdge + dx * i / steps;
                if (!HasTerrain(new Vector2(sample, bounds.min.y + 0.07f), Vector2.down, 0.13f))
                    return false;
            }

            return true;
        }

        private bool HasSideObstacle(Vector2 center, Vector2 size, float direction, float distance)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(terrain);
            Physics2D.BoxCast(center + Vector2.up * 0.02f, size - new Vector2(0f, 0.08f),
                0f, Vector2.right * direction, filter, hits, distance);
            foreach (var hit in hits)
                if (hit.collider.GetComponentInParent<DamageReceiver>() == null)
                    return true;

            return false;
        }

        public void ReturnTo(Vector2 position)
        {
            body.position = position;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
        }
        public void Stop() => body.linearVelocityX = 0f;

        public void React(float velocity) =>
            Move(Mathf.Clamp(velocity, -maximumReactionSpeed, maximumReactionSpeed));

        public bool HasSight(Vector2 point)
        {
            Vector2 delta = point - Position;
            return delta.sqrMagnitude < 0.0001f || !HasTerrain(Position, delta.normalized, delta.magnitude);
        }

        private bool Move(float speed, bool checkFullHeight = false)
        {
            if (!Supported || Mathf.Approximately(speed, 0f))
            {
                Stop();
                return false;
            }

            float direction = Mathf.Sign(speed);
            var bounds = hull.bounds;
            float advance = Mathf.Abs(speed) * Time.fixedDeltaTime;
            var edge = new Vector2(bounds.center.x + (bounds.extents.x + advance + 0.05f) * direction,
                bounds.min.y + 0.16f);
            bool hasGroundAhead = HasTerrain(edge, Vector2.down, 0.36f);
            bool blocked = checkFullHeight
                ? HasSideObstacle(bounds.center, bounds.size, direction, advance)
                : HasTerrain(bounds.center, Vector2.right * direction, bounds.extents.x + advance + 0.05f);
            body.linearVelocityX = hasGroundAhead && !blocked ? speed : 0f;
            return hasGroundAhead && !blocked;
        }

        private bool HasTerrain(Vector2 origin, Vector2 direction, float distance)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(terrain);
            Physics2D.Raycast(origin, direction, filter, hits, distance);
            foreach (var hit in hits)
                if (hit.collider.GetComponentInParent<DamageReceiver>() == null)
                    return true;

            return false;
        }
    }
}
