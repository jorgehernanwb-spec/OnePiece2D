using UnityEngine;
using UnityEngine.SceneManagement;
using Game.Combat;

namespace Game
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class PrototypeRun : MonoBehaviour
    {
        private sealed class Handoff
        {
            public string Destination;
            public string Entry;
            public RunState State;
            public RunProgress Progress;
            public float Health;
            public GuardMeter Guard;
        }

        private static Handoff pending;
        private Handoff arrival;
        private string entry;

        public RunState State { get; private set; } = new();
        public RunProgress Progress { get; private set; } = new();
        public bool IsLoading { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetHandoff() => pending = null;

        private void Awake()
        {
            entry = gameObject.scene.path;
            if (pending == null || pending.Destination != entry)
                return;

            arrival = pending;
            pending = null;
            entry = arrival.Entry;
            State = arrival.State;
            Progress = arrival.Progress;
        }

        internal bool TryRestoreDefense(out float health, out GuardMeter guard)
        {
            health = arrival?.Health ?? 0f;
            guard = arrival?.Guard;
            arrival = null;
            return guard != null;
        }

        internal bool TryAdvance(string destination)
        {
            var defense = GetComponent<LuffyDefense>();
            if (IsLoading || pending != null || State.Phase != RunPhase.Playing
                || defense == null || !defense.IsAvailableForCombat
                || destination == gameObject.scene.path || !Application.CanStreamedLevelBeLoaded(destination))
                return false;

            var transfer = new Handoff
            {
                Destination = destination,
                Entry = entry,
                State = State,
                Progress = Progress,
                Health = defense.Health,
                Guard = defense.Guard
            };
            pending = transfer;
            IsLoading = true;
            AsyncOperation load = SceneManager.LoadSceneAsync(destination, LoadSceneMode.Single);
            if (load == null)
            {
                pending = null;
                IsLoading = false;
                return false;
            }
            defense.enabled = false;
            load.completed += _ =>
            {
                if (pending == transfer)
                    pending = null;
            };
            return true;
        }

        public bool TryRestart() => TryRestart(completed: false);

        internal bool TryRestartCompletedLevel() => TryRestart(completed: true);

        private bool TryRestart(bool completed)
        {
            if (IsLoading || !Application.CanStreamedLevelBeLoaded(entry)
                || !(completed ? State.BeginCompletedLevelRestart() : State.BeginRestart()))
                return false;
            IsLoading = true;
            SceneManager.LoadSceneAsync(entry, LoadSceneMode.Single);
            return true;
        }
    }
}
