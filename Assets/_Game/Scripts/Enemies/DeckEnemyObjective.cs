using System;
using Game.Player;
using UnityEngine;

namespace Game.Enemies
{
    [DisallowMultipleComponent]
    public sealed class DeckEnemyObjective : MonoBehaviour
    {
        [SerializeField] private EncounterPirate[] members;
        [SerializeField] private int[] stageSizes;
        [SerializeField] private PrototypeRun run;
        [SerializeField] private string waveId;
        [SerializeField] private string zoneId;
        [SerializeField] private Transform reinforcementThreshold;
        [SerializeField] private SwordsmanEncounter reinforcementEncounter;

        private Action<Vector2>[] listeners;
        private bool[] settled;
        private int stage;
        private int first;
        private int remaining;
        private int defeated;
        private const double ReinforcementDelay = 3d;
        private PrototypeMovementBounds bounds;
        private double activateAt;
        private bool pending;

        public int RequiredCount => members.Length;
        public int DefeatedCount => defeated;
        public bool IsWaitingForReinforcements => pending;

        private void Awake()
        {
            listeners = new Action<Vector2>[members.Length];
            settled = new bool[members.Length];
            remaining = stageSizes[0];
            bounds = run.GetComponent<PrototypeMovementBounds>();
        }

        private void OnEnable()
        {
            bounds.Respawned += ResetSurvivors;
            for (int i = 0; i < members.Length; i++)
            {
                if (members[i] == null || settled[i])
                    continue;
                int index = i;
                listeners[i] ??= _ => Complete(index);
                members[i].DefeatedOnGround += listeners[i];
            }
        }

        private void OnDisable()
        {
            bounds.Respawned -= ResetSurvivors;
            for (int i = 0; i < members.Length; i++)
                if (members[i] != null)
                    members[i].DefeatedOnGround -= listeners[i];
        }

        private void Update()
        {
            if (!pending || Time.timeAsDouble < activateAt || ShipMenus.IsPaused || run.State.Phase != RunPhase.Playing
                || (reinforcementThreshold != null && run.transform.position.x < reinforcementThreshold.position.x))
                return;

            pending = false;
            for (int i = first; i < first + remaining; i++)
                members[i].gameObject.SetActive(true);
            if (reinforcementEncounter != null)
                reinforcementEncounter.gameObject.SetActive(true);
        }

        private void ResetSurvivors()
        {
            if (pending || run.State.Phase != RunPhase.Respawning)
                return;

            // Coordinated swordsmen reset through their encounter.
            for (int i = first; i < first + stageSizes[stage]; i++)
            {
                var member = members[i];
                if (member != null && member.isActiveAndEnabled && !settled[i]
                    && (member is not PirateSwordsman || stageSizes[stage] == 1))
                    member.ReturnToEncounterStart();
            }
        }

        private void Complete(int index)
        {
            // Each settled defeat contributes once, even if an enemy repeats its signal.
            if (settled[index])
                return;
            settled[index] = true;
            var member = members[index];
            member.DefeatedOnGround -= listeners[index];
            listeners[index] = null;
            defeated++;
            if (--remaining != 0)
                return;

            if (defeated == members.Length)
            {
                run.Progress.CompleteWave(waveId);
                run.Progress.CompleteZone(zoneId);
                return;
            }

            first = defeated;
            remaining = stageSizes[++stage];
            pending = true;
            activateAt = Time.timeAsDouble + (reinforcementThreshold == null ? ReinforcementDelay : 0d);
        }
    }
}
