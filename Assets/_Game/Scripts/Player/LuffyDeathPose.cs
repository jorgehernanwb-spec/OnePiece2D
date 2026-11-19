using UnityEngine;

namespace Game.Player
{
    public sealed class LuffyDeathPose : MonoBehaviour
    {
        private SpriteRenderer visual;
        private Animator animator;
        private BoxCollider2D hull;
        private Vector3 normalPosition;
        private Quaternion normalRotation;
        private float normalAnimatorSpeed;

        private void Awake()
        {
            visual = transform.Find("Visual").GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            hull = GetComponent<BoxCollider2D>();
            normalPosition = visual.transform.localPosition;
            normalRotation = visual.transform.localRotation;
        }

        public void Begin() => normalAnimatorSpeed = animator.speed;

        public void Sample(string state, float progress)
        {
            int stateHash = Animator.StringToHash("Base Layer." + state);
            animator.Play(stateHash, 0, Mathf.Min(progress, 0.999f));
            animator.Update(0f);
            var position = normalPosition;
            position.y = hull.offset.y - hull.size.y * 0.5f;
            visual.transform.SetLocalPositionAndRotation(position, normalRotation);
        }

        public void Restore()
        {
            animator.speed = normalAnimatorSpeed;
            visual.transform.SetLocalPositionAndRotation(normalPosition, normalRotation);
        }

        public void PauseAnimator() => animator.speed = 0f;

        public void Freeze() => animator.enabled = false;
    }
}
