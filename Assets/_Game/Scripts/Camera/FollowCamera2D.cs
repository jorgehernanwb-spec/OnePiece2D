using Game.Player;
using UnityEngine;

namespace Game.Cameras
{
    [RequireComponent(typeof(Camera))]
    public sealed class FollowCamera2D : MonoBehaviour
    {
        [SerializeField] private LuffyMotor target;
        [SerializeField] private Rect worldBounds = new(-10f, -4.8f, 46f, 12f);
        [SerializeField] private Vector2 deadZone = new(1.4f, 0.35f);
        [SerializeField] private Vector2 followOffset = new(0f, 0.3f);
        [SerializeField, Min(0.01f)] private float horizontalSmoothTime = 0.22f;
        [SerializeField, Min(0.01f)] private float verticalSmoothTime = 0.5f;

        [SerializeField, Range(0.3f, 1f)] private float defeatZoomScale = 0.72f;
        [SerializeField, Min(0.01f)] private float defeatZoomSmoothTime = 0.45f;

        private Camera view;
        private float zoom = 1f;
        private float zoomVelocity;
        private PrototypeMovementBounds respawn;
        private Vector2 goal;
        private Vector2 velocity;
        private float authoredSize;
        private bool focusDefeat;

        private void Awake()
        {
            view = GetComponent<Camera>();
            authoredSize = view.orthographicSize;
            respawn = target.GetComponent<PrototypeMovementBounds>();
        }

        private void OnEnable()
        {
            if (respawn != null)
                respawn.Respawned += SnapToTarget;
            SnapToTarget();
        }

        private void OnDisable()
        {
            if (respawn != null)
                respawn.Respawned -= SnapToTarget;
            view.orthographicSize = authoredSize;
        }

        private void LateUpdate()
        {
            var focus = (Vector2)target.transform.position + followOffset;
            if (focusDefeat)
            {
                goal = target.transform.position;
            }
            else
            {
                goal.x = TrackAxis(goal.x, focus.x, deadZone.x);
                if (target.IsGrounded)
                    goal.y = TrackAxis(goal.y, focus.y, deadZone.y);
            }


            zoom = Mathf.SmoothDamp(zoom, focusDefeat ? defeatZoomScale : 1f,
                ref zoomVelocity, defeatZoomSmoothTime);
            var halfView = FitViewport();
            goal = ClampCenter(goal, worldBounds, halfView);

            var current = transform.position;
            var next = new Vector2(
                Mathf.SmoothDamp(current.x, goal.x, ref velocity.x, horizontalSmoothTime),
                Mathf.SmoothDamp(current.y, goal.y, ref velocity.y, verticalSmoothTime));
            SetCenter(ClampCenter(next, worldBounds, halfView));
        }

        public void FocusDefeat() => focusDefeat = true;
        private void SnapToTarget()
        {
            var focus = (Vector2)target.GetComponent<Rigidbody2D>().position + followOffset;
            goal = ClampCenter(focus, worldBounds, FitViewport());
            velocity = Vector2.zero;
            SetCenter(goal);
        }

        private Vector2 FitViewport()
        {
            float aspect = Mathf.Max(0.001f, view.aspect);
            view.orthographicSize = Mathf.Min(authoredSize * zoom, Mathf.Min(worldBounds.height * 0.5f,
                worldBounds.width * 0.5f / aspect));
            return new Vector2(view.orthographicSize * aspect, view.orthographicSize);
        }

        private void SetCenter(Vector2 center)
        {
            transform.position = new Vector3(center.x, center.y, transform.position.z);
        }

        public static float TrackAxis(float center, float focus, float halfDeadZone)
        {
            return Mathf.Clamp(center, focus - halfDeadZone, focus + halfDeadZone);
        }

        public static Vector2 ClampCenter(Vector2 center, Rect bounds, Vector2 halfView)
        {
            halfView = Vector2.Min(halfView, bounds.size * 0.5f);
            return new Vector2(
                Mathf.Clamp(center.x, bounds.xMin + halfView.x, bounds.xMax - halfView.x),
                Mathf.Clamp(center.y, bounds.yMin + halfView.y, bounds.yMax - halfView.y));
        }

        private void OnValidate()
        {
            worldBounds.size = Vector2.Max(worldBounds.size, Vector2.one);
            deadZone = Vector2.Max(deadZone, Vector2.zero);
        }
    }
}
