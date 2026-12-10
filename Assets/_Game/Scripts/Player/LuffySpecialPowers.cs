using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    public interface ISpecialFinisherFunding
    {
        bool IsAvailable { get; }
    }

    [RequireComponent(typeof(PrototypeRun), typeof(LuffyDefense))]
    public sealed class LuffySpecialPowers : MonoBehaviour
    {
        [SerializeField] private SpecialPowerSettings settings = new();

        private PrototypeRun run;
        private LuffyDefense defense;
        private ISpecialFinisherFunding finisher;
        private SpecialPowerState powers;

        private bool HasFinisherFunding => finisher?.IsAvailable == true;
        public bool CanLaunch => isActiveAndEnabled && !run.IsLoading && run.State.Phase == RunPhase.Playing
            && defense.IsAvailableForCombat;
        public float Energy => powers.EnergyAt(Time.timeAsDouble);
        public float MaximumEnergy => powers.MaximumEnergy;
        public SpecialPower? NextRequiredPower => powers.NextRequiredPower;

        private void Awake()
        {
            run = GetComponent<PrototypeRun>();
            defense = GetComponent<LuffyDefense>();
            finisher = GetComponent<ISpecialFinisherFunding>();
            powers = run.Progress.GetOrCreateSpecialPowers(settings);
        }

        // Commit only when a genuine attack launches. Its own hitbox is responsible for damage.
        public bool TryCommitLaunch(SpecialPower power) =>
            CanLaunch && powers.TryCommitLaunch(power, Time.timeAsDouble, HasFinisherFunding);

        public SpecialPowerAvailability Inspect(SpecialPower power) =>
            powers.Inspect(power, Time.timeAsDouble, HasFinisherFunding);
    }
}
