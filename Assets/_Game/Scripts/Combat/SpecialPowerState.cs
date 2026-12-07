using System;
using UnityEngine;

namespace Game.Combat
{
    public enum SpecialPower { Pistol, GatlingGun, Bazooka }

    [Serializable]
    public struct SpecialPowerCost
    {
        [Min(0f)] public float energy;
        [Min(0.05f)] public float cooldown;

        public SpecialPowerCost(float energy, float cooldown)
        {
            this.energy = energy;
            this.cooldown = cooldown;
        }
    }

    [Serializable]
    public sealed class SpecialPowerSettings
    {
        [Min(1f)] public float maximumEnergy = 100f;
        [Min(0.01f)] public float recoveryPerSecond = 12f;
        [Min(0f)] public float recoveryDelay = 1.25f;
        public SpecialPowerCost pistol = new(20f, 2f);
        public SpecialPowerCost gatlingGun = new(35f, 4f);
        public SpecialPowerCost bazooka = new(50f, 6f);
    }

    public readonly struct SpecialPowerAvailability
    {
        internal SpecialPowerAvailability(bool unlocked, float cost, double cooldownRemaining,
            float energyShortfall, bool usesFinisherFunding)
        {
            Unlocked = unlocked;
            Cost = cost;
            CooldownRemaining = cooldownRemaining;
            EnergyShortfall = energyShortfall;
            UsesFinisherFunding = usesFinisherFunding;
        }

        public bool Unlocked { get; }
        public float Cost { get; }
        public double CooldownRemaining { get; }
        public float EnergyShortfall { get; }
        public bool UsesFinisherFunding { get; }
        public bool Ready => Unlocked && CooldownRemaining <= 0d
            && (EnergyShortfall == 0f || UsesFinisherFunding);
    }

    public sealed class SpecialPowerState
    {
        private readonly SpecialEnergy energy;
        private readonly SpecialPowerCost[] costs;
        private readonly double[] readyAt;
        private int firstUses;

        public SpecialPowerState(SpecialPowerSettings settings)
        {
            energy = new SpecialEnergy(settings.maximumEnergy, settings.recoveryPerSecond, settings.recoveryDelay);
            costs = new[] { Normalize(settings.pistol), Normalize(settings.gatlingGun), Normalize(settings.bazooka) };
            readyAt = new double[costs.Length];
        }

        public float MaximumEnergy => energy.Maximum;
        public float EnergyAt(double now) => energy.AvailableAt(now);
        public SpecialPower? NextRequiredPower => firstUses < costs.Length ? (SpecialPower)firstUses : null;

        public SpecialPowerAvailability Inspect(SpecialPower power, double now, bool finisherFunding = false)
        {
            int index = (int)power;
            if ((uint)index >= (uint)costs.Length)
                throw new ArgumentOutOfRangeException(nameof(power));

            float cost = costs[index].energy;
            float shortfall = Mathf.Max(0f, cost - energy.AvailableAt(now));
            bool unlocked = NextRequiredPower is null || NextRequiredPower == power;
            bool funded = finisherFunding && unlocked && shortfall > 0f
                && (NextRequiredPower == power || power == SpecialPower.Bazooka);
            return new SpecialPowerAvailability(unlocked, cost, Math.Max(0d, readyAt[index] - now), shortfall, funded);
        }

        public bool TryCommitLaunch(SpecialPower power, double now, bool finisherFunding = false)
        {
            var availability = Inspect(power, now, finisherFunding);
            if (!availability.Ready)
                return false;

            energy.Consume(availability.Cost, now);
            int index = (int)power;
            readyAt[index] = now + costs[index].cooldown;
            if (NextRequiredPower == power)
                firstUses++;
            return true;
        }

        private SpecialPowerCost Normalize(SpecialPowerCost cost) =>
            new(Mathf.Clamp(SpecialEnergy.FiniteOr(cost.energy, MaximumEnergy), 0f, MaximumEnergy),
                Mathf.Max(0.05f, SpecialEnergy.FiniteOr(cost.cooldown, 0.05f)));
    }

    internal sealed class SpecialEnergy
    {
        private readonly float recoveryRate;
        private readonly float recoveryDelay;
        private float stored;
        private double recoveryAt;

        public SpecialEnergy(float maximum, float rate, float delay)
        {
            Maximum = stored = Mathf.Max(1f, FiniteOr(maximum, 100f));
            recoveryRate = Mathf.Max(0.01f, FiniteOr(rate, 12f));
            recoveryDelay = Mathf.Max(0f, FiniteOr(delay, 1.25f));
        }

        public float Maximum { get; }

        public float AvailableAt(double now) =>
            (float)Math.Min(Maximum, stored + Math.Max(0d, now - recoveryAt) * recoveryRate);

        public void Consume(float cost, double now)
        {
            stored = Mathf.Max(0f, AvailableAt(now) - cost);
            recoveryAt = now + recoveryDelay;
        }

        internal static float FiniteOr(float value, float fallback) => float.IsFinite(value) ? value : fallback;
    }
}
