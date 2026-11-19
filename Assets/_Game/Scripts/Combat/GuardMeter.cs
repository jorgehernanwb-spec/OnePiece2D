using UnityEngine;

namespace Game.Combat
{
    public sealed class GuardMeter
    {
        public GuardMeter(float maximum) => Value = Maximum = maximum;
        public float Maximum { get; }
        public float Value { get; private set; }
        private double brokenUntil;
        private double recoveryAt;

        public bool IsBroken(double now) => now < brokenUntil;
        public bool CanGuard(double now) => Value > 0f && !IsBroken(now);

        public bool Spend(float cost, double now, float breakDuration)
        {
            bool affordable = Value >= cost;
            Value = Mathf.Max(0f, Value - cost);
            if (Value == 0f)
                brokenUntil = now + breakDuration;
            return affordable;
        }

        public void Tick(double now, float delta, bool held, float recoveryDelay, float recoveryPerSecond)
        {
            if (held)
                recoveryAt = now + recoveryDelay;
            else if (!IsBroken(now) && now >= recoveryAt)
                Value = Mathf.Min(Maximum, Value + recoveryPerSecond * delta);
        }
    }
}
