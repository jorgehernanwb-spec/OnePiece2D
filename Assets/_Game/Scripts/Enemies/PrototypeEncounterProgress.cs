using System;
using System.Collections.Generic;
using Game.Items;
using UnityEngine;

namespace Game.Enemies
{
    public sealed class PrototypeEncounterProgress : MonoBehaviour
    {
        public const string DeckZone = "prototype.central-deck";
        public const string DeckWave = "prototype.central-deck.swordsman";
        public const string DeckDrop = "prototype.central-deck.swordsman.drop";

        [SerializeField] private PirateSwordsman[] members;
        [SerializeField] private RunPickup dropPrefab;

        private readonly Dictionary<PirateSwordsman, Action<Vector2>> listeners = new();
        private readonly HashSet<string> defeated = new();
        private PrototypeRun run;

        private void OnEnable()
        {
            foreach (var member in members)
            {
                Action<Vector2> listener = floor => RecordDefeat(member.ProgressId, floor);
                listeners.Add(member, listener);
                member.DefeatedOnGround += listener;
            }
        }

        private void OnDisable()
        {
            foreach (var member in listeners)
                if (member.Key != null)
                    member.Key.DefeatedOnGround -= member.Value;
            listeners.Clear();
        }

        private void Start() => run = FindAnyObjectByType<PrototypeRun>();

        private void RecordDefeat(string id, Vector2 floor)
        {
            if (run == null || !defeated.Add(id) || defeated.Count != members.Length ||
                !run.Progress.CompleteWave(DeckWave))
                return;

            run.Progress.CompleteZone(DeckZone);
            var item = Instantiate(dropPrefab, floor + Vector2.up * 0.18f, Quaternion.identity);
            item.Register(run, DeckDrop, dropped: true);
        }
    }
}
