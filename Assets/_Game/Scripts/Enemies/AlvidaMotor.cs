using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    [RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
    public sealed class AlvidaMotor : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private LayerMask terrain = 1;
        [SerializeField] private Vector2 arenaX = new(-4f, 4f);
        [SerializeField, Min(0.01f)] private float walkSpeed = 1.55f;
        [SerializeField, Min(0.01f)] private float acceleration = 6f;
        [SerializeField, Min(0.01f)] private float stoppingDistance = 1.8f;
        [SerializeField, Min(0f)] private float resumeMargin = 0.25f;
        [SerializeField, Min(0f)] private float facingDeadZone = 0.12f;
        [SerializeField] private bool fireAnimationEvents;

        private static readonly int Walking = Animator.StringToHash("Walking");
        private const float Skin = 0.035f;
        private const float SupportReach = 0.12f;
        private const float MinimumGroundNormal = 0.65f;
        private readonly List<RaycastHit2D> hits = new();
        private Rigidbody2D body;
        private BoxCollider2D hull;
        private SpriteRenderer sprite;
        private Animator animator;
        private ContactFilter2D terrainFilter;
        private bool approaching;
        private bool attackLocked;

        public Transform Target { get => target; set => target = value; }
        public bool Supported { get; private set; }

        internal void SetAttackLock(bool locked)
        {
            attackLocked = locked;
            if (locked)
            {
                approaching = false;
                SetSpeed(0f);
            }
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            hull = GetComponent<BoxCollider2D>();
            sprite = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            // The inherited preview Idle contains an empty event.
            animator.fireEvents = fireAnimationEvents;
            terrainFilter = new ContactFilter2D { useTriggers = false };
            terrainFilter.SetLayerMask(terrain);
        }

        private void FixedUpdate()
        {
            Bounds bounds = hull.bounds;
            Supported = HasSupport(bounds, 0f);
            if (!Supported || target == null || attackLocked)
            {
                approaching = false;
                SetSpeed(0f);
                return;
            }

            float delta = target.position.x - body.position.x;
            if (Mathf.Abs(delta) > facingDeadZone)
                sprite.flipX = delta < 0f;

            float distance = Mathf.Abs(delta);
            approaching = distance > stoppingDistance + (approaching ? 0f : resumeMargin);
            if (!approaching)
            {
                SetSpeed(0f);
                return;
            }

            float dt = Time.fixedDeltaTime;
            float remaining = distance - stoppingDistance;
            float desired = Mathf.Sign(delta) * Mathf.Min(walkSpeed, Mathf.Sqrt(2f * acceleration * remaining));
            float speed = Mathf.MoveTowards(body.linearVelocityX, desired, acceleration * dt);
            float advance = speed * dt;
            if (advance * delta > 0f)
                advance = Mathf.Sign(advance) * Mathf.Min(Mathf.Abs(advance), remaining);

            float room = advance > 0f
                ? Mathf.Max(0f, Mathf.Max(arenaX.x, arenaX.y) - bounds.max.x)
                : Mathf.Max(0f, bounds.min.x - Mathf.Min(arenaX.x, arenaX.y));
            advance = Mathf.Sign(advance) * Mathf.Min(Mathf.Abs(advance), room);
            SetSpeed(Mathf.Abs(advance) > 0.0001f && HasSupport(bounds, advance) && !HasWall(bounds, advance)
                ? advance / dt : 0f);
        }

        private bool HasSupport(Bounds bounds, float advance)
        {
            float left = bounds.min.x + (advance < 0f ? -Skin : Skin) + advance;
            float right = bounds.max.x + (advance > 0f ? Skin : -Skin) + advance;
            float height = bounds.min.y + Skin;
            return HasGround(left, height) && HasGround(right, height);
        }

        private bool HasGround(float x, float y)
        {
            Physics2D.Raycast(new Vector2(x, y), Vector2.down, terrainFilter, hits, SupportReach);
            foreach (var hit in hits)
                if (hit.collider.attachedRigidbody != body && hit.fraction > 0f && hit.normal.y >= MinimumGroundNormal)
                    return true;
            return false;
        }

        private bool HasWall(Bounds bounds, float advance)
        {
            Vector2 size = (Vector2)bounds.size - new Vector2(0f, Skin * 2f);
            Physics2D.BoxCast(bounds.center, size, 0f, Vector2.right * Mathf.Sign(advance),
                terrainFilter, hits, Mathf.Abs(advance) + Skin);
            foreach (var hit in hits)
                if (hit.collider.attachedRigidbody != body)
                    return true;
            return false;
        }

        private void SetSpeed(float speed)
        {
            body.linearVelocityX = speed;
            animator.SetBool(Walking, speed != 0f);
        }

        private void OnDisable()
        {
            approaching = false;
            SetSpeed(0f);
        }
    }
}
