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

        private Animator animator;
        private AlvidaCombat combat;
        private AlvidaBoss boss;
        private double hitStarted = double.NegativeInfinity;
        private bool defeatRequested;

        private void Awake()
        {
            animator = GetComponent<Animator>();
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
        }
    }
}
