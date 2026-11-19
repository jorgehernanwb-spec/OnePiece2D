using UnityEngine;

namespace Game.Player
{
    public enum HatPhase { Exploration, Combat, PuttingOn }

    public sealed class LuffyHat : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float postAttackDelay = 2.5f;
        [SerializeField, Min(0.01f)] private float putOnDuration = 0.5f;

        private double readyAt;
        private double finishAt;

        public HatPhase Phase { get; private set; }
        public float PutOnDuration => Mathf.Max(0.01f, putOnDuration);

        public void NotifyAttack(double attackEndsAt)
        {
            Phase = HatPhase.Combat;
            readyAt = attackEndsAt + postAttackDelay;
        }

        public void Tick(double now, bool compatible)
        {
            if (Phase == HatPhase.Combat && compatible && now >= readyAt)
            {
                finishAt = now + PutOnDuration;
                Phase = HatPhase.PuttingOn;
            }
            else if (Phase == HatPhase.PuttingOn)
            {
                if (!compatible)
                    Phase = HatPhase.Combat;
                else if (now >= finishAt)
                    Phase = HatPhase.Exploration;
            }
        }

        public void ResetHat() => Phase = HatPhase.Exploration;
    }
}
