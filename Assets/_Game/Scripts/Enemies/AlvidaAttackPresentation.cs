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

        private Animator animator;
        private AlvidaCombat combat;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            if (!TryGetComponent(out combat))
                enabled = false;
        }

        private void Update()
        {
            bool attacking = combat.Phase != AlvidaAttackPhase.Idle;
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
            if (animator != null && combat != null)
            {
                animator.SetBool(Sweeping, false);
                animator.SetBool(Smashing, false);
                animator.SetBool(Impacting, false);
            }
        }
    }
}
