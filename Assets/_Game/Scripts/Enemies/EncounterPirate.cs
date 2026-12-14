using System;
using Game.Combat;
using UnityEngine;

using Game.Audio;

namespace Game.Enemies
{
    public abstract class EncounterPirate : DamageReceiver
    {
        [SerializeField, Min(1)] private float maximumHealth = 85f;
        [SerializeField] private string progressId;

        private PrototypeRun run;
        private Vector2 encounterStart;

        protected SwordsmanEncounter encounter;
        protected SwordsmanMotor motor;

        internal virtual bool IgnoreEncounterBodyCollisions => true;

        public override CombatTeam Team => CombatTeam.Pirate;
        public override bool CanReceiveDamage => base.CanReceiveDamage && Health > 0f;
        public float MaximumHealth => maximumHealth;
        public float Health { get; private set; }
        public string ProgressId => progressId;
        public int Facing => motor.Facing;
        public event Action<Vector2> DefeatedOnGround;

        protected virtual void Awake()
        {
            motor = GetComponent<SwordsmanMotor>();
            Health = maximumHealth;
        }

        protected virtual void Start()
        {
            encounterStart = motor.Position;
            run = FindAnyObjectByType<PrototypeRun>();
            if (string.IsNullOrEmpty(progressId))
                progressId = Guid.NewGuid().ToString("N");
            if (run != null && !run.Progress.RegisterSpawn(progressId, Health))
            {
                gameObject.SetActive(false);
                Destroy(gameObject);
            }
        }

        internal void BindEncounter(SwordsmanEncounter owner) => encounter = owner;

        public void ReturnToEncounterStart()
        {
            if (!CanReceiveDamage)
                return;

            ResetAction();
            encounter?.Release(this);
            motor.ReturnTo(encounterStart);
        }

        protected abstract void ResetAction();

        protected virtual void OnDisable() => encounter?.Release(this);

        protected void ApplyDamage(float damage)
        {
            Health = Mathf.Max(0f, Health - damage);
            run?.Progress.RecordHealth(progressId, Health);
        }

        protected void NotifyDefeatedOnGround()
        {
            ShipAudio.Play(ShipCue.EnemyDown, this);
            var bounds = GetComponent<BoxCollider2D>().bounds;
            DefeatedOnGround?.Invoke(new Vector2(bounds.center.x, bounds.min.y));
        }
    }
}
