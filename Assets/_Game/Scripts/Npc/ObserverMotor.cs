using System.Collections.Generic;
using Game.Combat;
using UnityEngine;

namespace Game.Npc
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class ObserverMotor : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float speed = 3.4f;
        [SerializeField] private Vector2 hullSize = new(0.36f, 0.90f);
        [SerializeField] private LayerMask terrain = 1;
        [SerializeField, Min(0.1f)] private float jumpImpulse = 5.5f;
        [SerializeField, Min(0.1f)] private float jumpGravity = 18f;
        [SerializeField, Min(0.1f)] private float airSpeed = 6f;
        [SerializeField, Min(0.5f)] private float maximumSpan = 3.6f;
        [SerializeField, Min(0.1f)] private float maximumRise = 0.72f;
        [SerializeField, Min(0.1f)] private float maximumDrop = 1.1f;
        [SerializeField, Min(0.01f)] private float landingTolerance = 0.18f;
        private readonly List<RaycastHit2D> hits = new();
        private Rigidbody2D body;
        private Vector2 launch;
        private Vector2 landing;
        private float flightTime;
        private float flightElapsed;

        public Vector2 Position => body.position;
        public int Facing { get; private set; } = 1;
        public string LastTraversalDecision { get; private set; }
        internal bool IsFlying => flightElapsed < flightTime;
        internal bool IsRising => flightElapsed < jumpImpulse / jumpGravity;
        internal float AirAnimationProgress => IsRising
            ? Mathf.InverseLerp(0f, jumpImpulse / jumpGravity, flightElapsed)
            : Mathf.InverseLerp(jumpImpulse / jumpGravity, flightTime, flightElapsed);

        private void Awake() => body = GetComponent<Rigidbody2D>();

        public void Face(float x)
        {
            float delta = x - Position.x;
            if (Mathf.Abs(delta) > 0.025f)
                Facing = delta > 0f ? 1 : -1;
        }

        public bool TryStep(float targetX, float speedMultiplier = 1f)
        {
            Vector2 feet = Position;
            float nextX = Mathf.MoveTowards(feet.x, targetX, speed * speedMultiplier * Time.fixedDeltaTime);
            float distance = Mathf.Abs(nextX - feet.x);
            if (distance <= 0.0001f)
                return false;

            float direction = Mathf.Sign(nextX - feet.x);
            float halfWidth = hullSize.x * 0.5f;
            if (!SupportedAt(feet) || !TryFloor(nextX, feet.y, out float nextY) ||
                Mathf.Abs(nextY - feet.y) > distance * 0.4f + 0.001f ||
                !TryFloor(nextX + halfWidth * direction, nextY, out float frontY))
                return false;

            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(terrain);
            // Keep the uphill corner above the ramp, including when walking downhill.
            Vector2 step = new(nextX - feet.x, nextY - feet.y);
            TryFloor(feet.x - halfWidth * direction, feet.y, out float rearY);
            float rise = Mathf.Max(frontY, rearY) - Mathf.Min(feet.y, nextY);
            float clearance = 0.03f + Mathf.Clamp(rise, 0f, halfWidth * 0.4f);
            Vector2 size = hullSize - Vector2.up * (2f * clearance);
            Vector2 center = feet + Vector2.up * (hullSize.y * 0.5f + clearance);
            Physics2D.BoxCast(center, size, 0f, step.normalized, filter, hits, step.magnitude + 0.025f);
            foreach (var hit in hits)
                if (IsTerrain(hit.collider))
                    return false;

            Face(targetX);
            body.MovePosition(new Vector2(nextX, nextY));
            return true;
        }

        private bool TryFloor(float x, float y, out float floor)
        {
            floor = float.NegativeInfinity;
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(terrain);
            Physics2D.Raycast(new Vector2(x, y + 0.1f), Vector2.down, filter, hits, 0.2f);
            foreach (var hit in hits)
                if (hit.fraction > 0f && hit.normal.y >= 0.65f && IsTerrain(hit.collider))
                    floor = Mathf.Max(floor, hit.point.y);
            return !float.IsNegativeInfinity(floor);
        }

        private bool SupportedAt(Vector2 feet)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(terrain);
            Physics2D.Raycast(feet + Vector2.up * 0.08f, Vector2.down, filter, hits, 0.14f);
            foreach (var hit in hits)
                if (hit.normal.y >= 0.65f && IsTerrain(hit.collider))
                    return true;
            return false;
        }

        public bool TryBeginTraversal(Vector2 targetFeet, float destinationX, float minimumDistance)
        {
            Vector2 start = Position;
            if (IsFlying)
                return false;
            if (!SupportedAt(start))
            {
                LastTraversalDecision = "No supported takeoff";
                return false;
            }
            if (targetFeet.y - start.y > maximumRise + landingTolerance ||
                start.y - targetFeet.y > maximumDrop + landingTolerance)
            {
                LastTraversalDecision = "Target height outside traversal limits";
                return false;
            }

            float direction = Mathf.Sign(targetFeet.x - start.x);
            float bestError = float.PositiveInfinity;
            bool foundSupport = false;
            for (float distance = 0.5f; distance <= maximumSpan + 0.001f; distance += 0.2f)
            {
                float x = start.x + direction * distance;
                if ((targetFeet.x - x) * direction < minimumDistance)
                    break;
                if (!TryLanding(x, start.y, out float y) || Mathf.Abs(y - targetFeet.y) > landingTolerance)
                    continue;
                foundSupport = true;

                float error = Mathf.Abs(x - destinationX);
                if (error >= bestError)
                    continue;
                var end = new Vector2(x, y);
                float rise = end.y - start.y;
                if (rise > maximumRise || rise < -maximumDrop)
                    continue;
                float discriminant = jumpImpulse * jumpImpulse - 2f * jumpGravity * rise;
                if (discriminant <= 0f)
                    continue;
                float time = (jumpImpulse + Mathf.Sqrt(discriminant)) / jumpGravity;
                if (distance > time * airSpeed || !ClearArc(start, end, time))
                    continue;

                bestError = error;
                landing = end;
                flightTime = time;
            }

            if (float.IsPositiveInfinity(bestError))
            {
                LastTraversalDecision = foundSupport ? "No clear arc within movement limits" : "No supported landing";
                return false;
            }

            launch = start;
            flightElapsed = 0f;
            Face(landing.x);
            LastTraversalDecision = "Traversal accepted";
            return true;
        }

        public bool AdvanceTraversal()
        {
            flightElapsed = Mathf.Min(flightElapsed + Time.fixedDeltaTime, flightTime);
            body.MovePosition(IsFlying ? ArcPoint(launch, landing, flightTime, flightElapsed) : landing);
            return IsFlying;
        }

        private bool TryLanding(float x, float startY, out float surfaceY)
        {
            surfaceY = 0f;
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(terrain);
            Physics2D.Raycast(new Vector2(x, startY + maximumRise + 0.035f), Vector2.down,
                filter, hits, maximumRise + maximumDrop + 0.035f);
            bool found = false;
            foreach (var hit in hits)
            {
                if (hit.normal.y < 0.65f || !IsTerrain(hit.collider) || (found && hit.point.y <= surfaceY))
                    continue;
                surfaceY = hit.point.y;
                found = true;
            }

            float half = hullSize.x * 0.5f;
            return found && SupportedAt(new Vector2(x - half, surfaceY)) &&
                SupportedAt(new Vector2(x + half, surfaceY));
        }

        private bool ClearArc(Vector2 start, Vector2 end, float duration)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(terrain);
            Vector2 offset = Vector2.up * (hullSize.y * 0.5f + 0.02f);
            Vector2 size = hullSize - Vector2.up * 0.04f;
            Vector2 previous = start;
            int steps = Mathf.CeilToInt(duration / Time.fixedDeltaTime);
            for (int i = 1; i <= steps; i++)
            {
                Vector2 point = i == steps ? end : ArcPoint(start, end, duration, duration * i / steps);
                Vector2 delta = point - previous;
                Physics2D.BoxCast(previous + offset, size, 0f, delta.normalized, filter, hits, delta.magnitude);
                foreach (var hit in hits)
                    if (IsTerrain(hit.collider))
                        return false;
                previous = point;
            }
            return true;
        }

        private Vector2 ArcPoint(Vector2 start, Vector2 end, float duration, float elapsed) =>
            new(Mathf.Lerp(start.x, end.x, elapsed / duration),
                start.y + elapsed * (jumpImpulse - 0.5f * jumpGravity * elapsed));

        private static bool IsTerrain(Collider2D collider) =>
            collider.GetComponentInParent<DamageReceiver>() == null;
    }
}
