using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(Animator))]
    public sealed class AlvidaAttackPresentation : MonoBehaviour
    {
        private static readonly int Sweeping = Animator.StringToHash("Sweeping");
        private static readonly int SweepTime = Animator.StringToHash("SweepTime");
        private static readonly int Smashing = Animator.StringToHash("Smashing");
        private static readonly int SmashTime = Animator.StringToHash("SmashTime");
        private static readonly int Impacting = Animator.StringToHash("Impacting");
        private static readonly int ImpactTime = Animator.StringToHash("ImpactTime");
        private static readonly int ReactingToHit = Animator.StringToHash("ReactingToHit");
        private static readonly int HitTime = Animator.StringToHash("HitTime");
        private static readonly int Defeated = Animator.StringToHash("Defeated");
        private const float HitDuration = 0.60f;

        [SerializeField] private bool alignCampaignSprites;

        private readonly Dictionary<Sprite, Sprite> alignedSprites = new();
        private SpriteRenderer renderer;
        private Sprite appliedSprite;
        private Sprite sourceSprite;
        private Animator animator;
        private AlvidaCombat combat;
        private AlvidaBoss boss;
        private double hitStarted = double.NegativeInfinity;
        private bool defeatRequested;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            renderer = GetComponent<SpriteRenderer>();
            boss = GetComponent<AlvidaBoss>();
            if (!TryGetComponent(out combat))
                enabled = false;
            if (boss != null)
                boss.Defeated += BeginDefeat;
        }

        private void OnEnable()
        {
            if (boss != null)
                boss.Damaged += BeginHit;
        }

        private void BeginHit()
        {
            if (CanShowHit())
                hitStarted = Time.timeAsDouble;
        }

        private void BeginDefeat() => defeatRequested = true;

        private bool CanShowHit() =>
            boss != null && boss.isActiveAndEnabled
            && boss.State is AlvidaBossState.Phase1 or AlvidaBossState.Phase2
            && boss.Health < boss.MaximumHealth && combat.Phase == AlvidaAttackPhase.Idle;

        private void Update()
        {
            if (defeatRequested && boss.State != AlvidaBossState.Defeated)
                defeatRequested = false;
            animator.SetBool(Defeated, defeatRequested);

            bool attacking = !defeatRequested && combat.Phase != AlvidaAttackPhase.Idle;
            bool sweeping = attacking && combat.CurrentAttack == AlvidaAttack.Sweep;
            bool smashing = attacking && combat.CurrentAttack == AlvidaAttack.Smash;
            bool impacting = attacking && combat.CurrentAttack == AlvidaAttack.Impact;
            animator.SetBool(Sweeping, sweeping);
            animator.SetBool(Smashing, smashing);
            animator.SetBool(Impacting, impacting);
            if (sweeping)
                SampleAttack(SweepTime, 0.36f, 0.52f, 0.84f);
            else if (smashing)
                SampleAttack(SmashTime, 0.70f, 0.82f, 1.40f);
            else if (impacting)
                SampleAttack(ImpactTime, 0.55f, 0.73f, 1.43f);

            if (!CanShowHit())
                hitStarted = double.NegativeInfinity;

            double hitElapsed = Time.timeAsDouble - hitStarted;
            bool reacting = hitElapsed < HitDuration;
            animator.SetBool(ReactingToHit, reacting);
            if (reacting)
                animator.SetFloat(HitTime, (float)(hitElapsed / HitDuration));
        }

        private void LateUpdate()
        {
            if (!alignCampaignSprites || renderer == null || renderer.sprite == null || renderer.sprite == appliedSprite)
                return;

            Sprite original = renderer.sprite;
            if (!alignedSprites.TryGetValue(original, out var aligned))
            {
                // Keep authored silhouettes and timing. Adjust the common support line
                // and the apparent scale of the unusually short hammer sequence.
                Vector2 pivot = original.pivot;
                float ppu = original.pixelsPerUnit;
                if (original.name.StartsWith("Walk_", System.StringComparison.Ordinal))
                    pivot.y -= 1f;
                else if (original.name is "Sweep_01" or "Sweep_02" or "Sweep_03" or "Sweep_04")
                    pivot.y -= 2f;
                else if (original.name.StartsWith("Smash_", System.StringComparison.Ordinal))
                {
                    ppu = 196f;
                    pivot.x += 14f;
                }
                else if (original.name.StartsWith("Impact_", System.StringComparison.Ordinal))
                    pivot.x += 12f;

                if (pivot == original.pivot && Mathf.Approximately(ppu, original.pixelsPerUnit))
                {
                    appliedSprite = null;
                    sourceSprite = null;
                    return;
                }

                aligned = Sprite.Create(original.texture, original.rect, new Vector2(pivot.x / original.rect.width, pivot.y / original.rect.height), ppu,
                    0, SpriteMeshType.FullRect);
                aligned.name = original.name;
                alignedSprites.Add(original, aligned);
            }

            sourceSprite = original;
            appliedSprite = aligned;
            renderer.sprite = aligned;
        }

        private void SampleAttack(int timeParameter, float activeStart, float recoveryStart, float duration)
        {
            (float start, float end) = combat.Phase switch
            {
                AlvidaAttackPhase.Anticipation => (0f, activeStart),
                AlvidaAttackPhase.Active => (activeStart, recoveryStart),
                _ => (recoveryStart, duration)
            };
            // Keep the sample inside its phase, including when rendering leads the next physics step.
            float progress = Mathf.Clamp(combat.PhaseProgress, 0.0001f, 0.9999f);
            animator.SetFloat(timeParameter, Mathf.Lerp(start, end, progress) / duration);
        }

        private void OnDisable()
        {
            if (boss != null)
                boss.Damaged -= BeginHit;
            hitStarted = double.NegativeInfinity;

            if (animator != null && combat != null)
            {
                animator.SetBool(Sweeping, false);
                animator.SetBool(Smashing, false);
                animator.SetBool(Impacting, false);
                animator.SetBool(ReactingToHit, false);
            }
        }

        private void OnDestroy()
        {
            if (boss != null)
                boss.Defeated -= BeginDefeat;
            foreach (var sprite in alignedSprites.Values)
                Destroy(sprite);
        }
    }
}
