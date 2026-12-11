using System.Collections.Generic;
using UnityEngine;
using Game.Combat;

namespace Game
{
    public enum EnemySpawnState { Pending, Spawned, Defeated }

    public readonly struct EnemyRunRecord
    {
        public EnemyRunRecord(EnemySpawnState state, float health)
        {
            State = state;
            Health = health;
        }

        public EnemySpawnState State { get; }
        public float Health { get; }
    }

    public readonly struct RunItemRecord
    {
        public RunItemRecord(Vector2 position, bool dropped, bool collected)
        {
            Position = position;
            Dropped = dropped;
            Collected = collected;
        }

        public Vector2 Position { get; }
        public bool Dropped { get; }
        public bool Collected { get; }
    }

    public sealed class RunProgress
    {
        private readonly Dictionary<string, EnemyRunRecord> enemies = new();
        private readonly Dictionary<string, RunItemRecord> items = new();
        private readonly HashSet<string> zones = new();
        private readonly HashSet<string> waves = new();
        private readonly HashSet<string> conversations = new();
        private SpecialPowerState specialPowers;

        public SpecialPowerState GetOrCreateSpecialPowers(SpecialPowerSettings settings) =>
            specialPowers ??= new SpecialPowerState(settings);

        public bool DeclareEnemy(string id) => enemies.TryAdd(id, new EnemyRunRecord(EnemySpawnState.Pending, 0f));

        public bool RegisterSpawn(string id, float health)
        {
            if (enemies.TryGetValue(id, out var record) && record.State != EnemySpawnState.Pending)
                return false;

            enemies[id] = new EnemyRunRecord(EnemySpawnState.Spawned, health);
            return true;
        }

        public bool RecordHealth(string id, float health)
        {
            if (!enemies.TryGetValue(id, out var record) || record.State != EnemySpawnState.Spawned)
                return false;

            enemies[id] = health > 0f ? new EnemyRunRecord(EnemySpawnState.Spawned, health)
                : new EnemyRunRecord(EnemySpawnState.Defeated, 0f);
            return true;
        }

        public bool TryGetEnemy(string id, out EnemyRunRecord record) => enemies.TryGetValue(id, out record);

        public bool CompleteZone(string id) => zones.Add(id);
        public bool CompleteWave(string id) => waves.Add(id);
        public bool IsZoneComplete(string id) => zones.Contains(id);
        public bool IsWaveComplete(string id) => waves.Contains(id);
        internal void CompleteConversation(string id) => conversations.Add(id);
        public bool IsConversationComplete(string id) => conversations.Contains(id);

        public bool RegisterItem(string id, Vector2 position, bool dropped) =>
            items.TryAdd(id, new RunItemRecord(position, dropped, false));

        public bool CollectItem(string id)
        {
            if (!items.TryGetValue(id, out var item) || item.Collected)
                return false;

            items[id] = new RunItemRecord(item.Position, item.Dropped, true);
            return true;
        }

        public bool TryGetItem(string id, out RunItemRecord item) => items.TryGetValue(id, out item);
    }
}
