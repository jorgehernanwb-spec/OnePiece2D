using UnityEngine;

namespace Game.Player
{
    public enum DeathStage { Inactive, Hit, Fall, Hold, FadeOut, RespawnSupport, Reveal, Complete }

    public sealed class DeathTimeline
    {
        public DeathStage Stage { get; private set; }
        public bool IsFinal { get; private set; }
        public float Elapsed { get; private set; }

        public bool Begin(bool final)
        {
            if (Stage != DeathStage.Inactive && Stage != DeathStage.Complete)
                return false;
            IsFinal = final;
            Enter(DeathStage.Hit);
            return true;
        }

        public void Advance(float delta, float duration, bool ready = true)
        {
            Elapsed += delta;
            if (Elapsed < duration || !ready)
                return;
            switch (Stage)
            {
                case DeathStage.Hit: Enter(DeathStage.Fall); break;
                case DeathStage.Fall: Enter(DeathStage.Hold); break;
                case DeathStage.Hold: Enter(DeathStage.FadeOut); break;
                case DeathStage.FadeOut: Enter(IsFinal ? DeathStage.Complete : DeathStage.RespawnSupport); break;
                case DeathStage.RespawnSupport: Enter(DeathStage.Reveal); break;
                case DeathStage.Reveal: Enter(DeathStage.Complete); break;
            }
        }

        public void AdvanceFall(float delta, float duration, bool supported)
        {
            if (Stage != DeathStage.Fall)
                return;

            if (supported)
                Advance(delta, duration);
            else
                Elapsed = Mathf.Min(Elapsed + delta, duration * 0.59f);
        }

        public float Progress(float duration) => duration <= 0f ? 1f : Mathf.Clamp01(Elapsed / duration);

        private void Enter(DeathStage stage)
        {
            Stage = stage;
            Elapsed = 0f;
        }
    }
}
