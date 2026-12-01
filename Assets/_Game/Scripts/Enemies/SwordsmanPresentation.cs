using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public sealed class SwordsmanPresentation : MonoBehaviour
    {
        private Animator animator;
        private SpriteRenderer visual;
        private Color startingColor;
        private double impactFlashUntil = -1;

        public float Opacity => visual.color.a;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            visual = GetComponent<SpriteRenderer>();
            startingColor = visual.color;
        }

        private void Update()
        {
            if (impactFlashUntil < 0 || Time.timeAsDouble < impactFlashUntil)
                return;

            impactFlashUntil = -1;
            visual.color = startingColor;
        }

        internal void FlashImpact()
        {
            impactFlashUntil = Time.timeAsDouble + 0.10;
            visual.color = startingColor * new Color(1f, 0.55f, 0.55f);
        }

        public void Play(SwordsmanState state, float duration)
        {
            if (state == SwordsmanState.Jump)
            {
                animator.Play(Animator.StringToHash("Base Layer.Chase"), 0, 0.25f);
                animator.speed = 0f;
                return;
            }

            string clipName = state == SwordsmanState.Defeated ? "Knockdown" : state.ToString();
            animator.speed = 1f;
            if (duration > 0f)
            {
                foreach (var clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name != clipName)
                        continue;
                    animator.speed = clip.length / duration;
                    break;
                }
            }
            animator.Play(Animator.StringToHash("Base Layer." + clipName), 0, 0f);
        }

        public void Face(int facing) => visual.flipX = facing < 0;

        public void Fade(float opacity)
        {
            var color = startingColor;
            color.a *= opacity;
            visual.color = color;
        }
    }
}
