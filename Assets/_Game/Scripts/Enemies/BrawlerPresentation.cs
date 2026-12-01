using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public sealed class BrawlerPresentation : MonoBehaviour
    {
        [SerializeField] private Color resistedHitTint = new(1f, 0.55f, 0.55f);

        private readonly Dictionary<string, float> lengths = new();
        private Animator animator;
        private SpriteRenderer visual;
        private Color startingColor;
        // Entry times match the crouch and grounded poses in Death.anim.
        private const float DeathCrouch = 0.22f;
        private const float DeathContact = 0.35f;
        private const float DeathSettle = 0.41f;
        private static readonly int DeathState = Animator.StringToHash("Base Layer.Death");

        private string currentClip = "Idle";
        private double hitFlashUntil = -1;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            visual = GetComponent<SpriteRenderer>();
            startingColor = visual.color;
            if (animator.runtimeAnimatorController == null)
                return;

            foreach (var clip in animator.runtimeAnimatorController.animationClips)
                lengths[clip.name] = clip.length;
        }

        private void Update()
        {
            if (hitFlashUntil < 0 || Time.timeAsDouble < hitFlashUntil)
                return;

            hitFlashUntil = -1;
            visual.color = startingColor;
        }

        public void FlashResistedHit(float duration)
        {
            hitFlashUntil = Time.timeAsDouble + duration;
            visual.color = startingColor * resistedHitTint;
        }

        public void Play(BrawlerState state, float duration)
        {
            if (state == BrawlerState.Recovery)
            {
                animator.Play(Animator.StringToHash("Base Layer." + currentClip), 0, 1f);
                animator.speed = 0f;
                return;
            }

            string clipName = state switch
            {
                BrawlerState.Approach => "Idle",
                BrawlerState.Chase => "Walk",
                BrawlerState.AttackA => "PunchA",
                BrawlerState.AttackB => "PunchB",
                _ => state.ToString()
            };
            if (clipName == currentClip || !lengths.TryGetValue(clipName, out float length))
                return;

            currentClip = clipName;
            animator.speed = duration > 0f ? length / duration : 1f;
            animator.Play(Animator.StringToHash("Base Layer." + clipName), 0, 0f);
        }

        public float PlayDefeat(BrawlerState previous, float duration)
        {
            if (!lengths.TryGetValue("Death", out float length))
                return duration;

            var shown = animator.GetCurrentAnimatorStateInfo(0);
            float entry = previous switch
            {
                BrawlerState.Knockdown when shown.IsName("Base Layer.Knockdown")
                    && shown.normalizedTime >= 1f / 3f => DeathSettle,
                BrawlerState.Knockdown => DeathCrouch,
                BrawlerState.GetUp when shown.IsName("Base Layer.GetUp")
                    && shown.normalizedTime < 0.25f => DeathContact,
                BrawlerState.GetUp => DeathCrouch,
                _ => 0f
            };

            float progress = Mathf.Clamp01(entry / length);
            currentClip = "Death";
            animator.speed = length / duration;
            animator.Play(DeathState, 0, progress);
            return duration * (1f - progress);
        }

        public void HoldDefeatedPose()
        {
            if (currentClip != "Death")
                return;

            animator.Play(DeathState, 0, 1f);
            animator.speed = 0f;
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
