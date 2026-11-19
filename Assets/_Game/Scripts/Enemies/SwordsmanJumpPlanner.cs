using System.Collections.Generic;
using Game.Combat;
using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(SwordsmanMotor), typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class SwordsmanJumpPlanner : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float jumpSpeed = 8.7f;
        [SerializeField, Min(0.1f)] private float maximumHorizontalSpeed = 4.7f;
        [SerializeField, Min(0.8f)] private float maximumSpan = 3.6f;
        [SerializeField, Min(0f)] private float maximumRise = 1.5f;
        [SerializeField, Min(0f)] private float maximumDrop = 1.0f;
        [SerializeField] private LayerMask terrain = ~0;

        private Rigidbody2D body;
        private BoxCollider2D hull;
        private SwordsmanMotor motor;
        private readonly List<RaycastHit2D> contacts = new();
        private double nextProbe;

        public int JumpsStarted { get; private set; }
        public bool HasLanded => body.linearVelocityY <= 0f && motor.Supported;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            hull = GetComponent<BoxCollider2D>();
            motor = GetComponent<SwordsmanMotor>();
        }

        public static float DescendingTime(float velocity, float gravity, float rise)
        {
            if (gravity <= 0f)
                return 0f;
            float discriminant = velocity * velocity - 2f * gravity * rise;
            return discriminant < 0f ? 0f : (velocity + Mathf.Sqrt(discriminant)) / gravity;
        }

        public bool TryLaunch(Vector2 targetFeet, bool requireRise)
        {
            double now = Time.fixedTimeAsDouble;
            if (!HasLanded || now < nextProbe)
                return false;
            nextProbe = now + 0.12;

            float delta = targetFeet.x - body.position.x;
            if (Mathf.Abs(delta) < 0.5f)
                return false;
            float gravity = -Physics2D.gravity.y * body.gravityScale;
            if (gravity <= 0f)
                return false;

            float adjustedSpeed = jumpSpeed - gravity * Time.fixedDeltaTime * 0.5f;
            float startFeet = body.position.y + hull.offset.y - hull.size.y * 0.5f;
            float scanRise = Mathf.Min(maximumRise, adjustedSpeed * adjustedSpeed / (2f * gravity));
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(terrain);
            float bestScore = float.PositiveInfinity;
            float launchX = 0f;
            for (float distance = 0.7f; distance <= maximumSpan; distance += 0.25f)
            {
                float x = body.position.x + Mathf.Sign(delta) * distance;
                if (!FindSupport(x, startFeet, scanRise, filter, out float landingY))
                    continue;
                float rise = landingY - startFeet;
                if (requireRise && rise < 0.25f)
                    continue;
                float score = Mathf.Abs(targetFeet.x - x) + 1.7f * Mathf.Abs(targetFeet.y - landingY);
                if (score >= bestScore)
                    continue;

                float time = DescendingTime(adjustedSpeed, gravity, rise);
                if (time <= 0f || distance > maximumHorizontalSpeed * time)
                    continue;
                float xVelocity = (x - body.position.x) / time;
                if (!ClearArc(xVelocity, adjustedSpeed, gravity, time, filter))
                    continue;

                bestScore = score;
                launchX = xVelocity;
            }

            if (float.IsPositiveInfinity(bestScore))
                return false;
            body.linearVelocity = new Vector2(launchX, jumpSpeed);
            JumpsStarted++;
            return true;
        }

        private bool FindSupport(float x, float feet, float rise, ContactFilter2D filter, out float y)
        {
            float edge = hull.size.x * 0.5f - 0.035f;
            bool center = SurfaceAt(x, feet, rise, filter, out y);
            return center
                && SurfaceAt(x - edge, feet, rise, filter, out float left)
                && SurfaceAt(x + edge, feet, rise, filter, out float right)
                && Mathf.Abs(left - y) <= 0.04f && Mathf.Abs(right - y) <= 0.04f;
        }

        private bool SurfaceAt(float x, float feet, float rise, ContactFilter2D filter, out float y)
        {
            Physics2D.Raycast(new Vector2(x, feet + rise + 0.035f), Vector2.down,
                filter, contacts, rise + maximumDrop + 0.035f);
            y = float.NegativeInfinity;
            foreach (var hit in contacts)
                if (IsTerrain(hit.collider) && hit.normal.y >= 0.65f)
                    y = Mathf.Max(y, hit.point.y);
            return !float.IsNegativeInfinity(y);
        }

        private bool ClearArc(float xSpeed, float ySpeed, float gravity, float time, ContactFilter2D filter)
        {
            Vector2 origin = body.position + hull.offset;
            Vector2 previous = origin;
            var size = hull.size - Vector2.one * 0.035f;
            float step = Time.fixedDeltaTime;
            int steps = Mathf.CeilToInt(time / step);
            for (int i = 1; i <= steps; i++)
            {
                float t = Mathf.Min(time, i * step);
                Vector2 point = origin + new Vector2(xSpeed * t, ySpeed * t - gravity * t * t * 0.5f);
                Vector2 delta = point - previous;
                Physics2D.BoxCast(previous, size, 0f, delta.normalized, filter, contacts, delta.magnitude);
                foreach (var hit in contacts)
                    if (IsTerrain(hit.collider))
                        return false;
                previous = point;
            }
            return true;
        }

        private static bool IsTerrain(Collider2D collider) =>
            collider != null && collider.GetComponentInParent<DamageReceiver>() == null;
    }
}
