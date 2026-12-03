using Game.Combat;
using UnityEngine;

namespace Game.Enemies
{
    public sealed class SwordsmanEncounter : MonoBehaviour
    {
        [SerializeField] private EncounterPirate[] members;
        [SerializeField, Min(1)] private int maximumAttackers = 1;
        [SerializeField, Min(0f)] private float attackInterval = 0.22f;
        [SerializeField, Min(0f)] private float desiredSeparation = 0.85f;
        [SerializeField, Min(0f)] private float approachDistance = 2.2f;
        [SerializeField, Min(0.1f)] private float activationRadius = 9f;
        [SerializeField, Min(0f)] private float westPursuitExtension;

        private readonly AttackTurnQueue<EncounterPirate> turns = new();
        private PrototypeMovementBounds playerBounds;
        private PrototypeRun run;

        public int ActiveAttackers => turns.ActiveCount;

        private void Start()
        {
            for (int i = 0; i < members.Length; i++)
            {
                members[i].BindEncounter(this);
                var motor = members[i].GetComponent<SwordsmanMotor>();
                for (int j = i + 1; j < members.Length; j++)
                    if (members[i].IgnoreEncounterBodyCollisions && members[j].IgnoreEncounterBodyCollisions)
                        motor.IgnoreActor(members[j]);
            }

            run = FindAnyObjectByType<PrototypeRun>();
            var player = FindAnyObjectByType<LuffyDefense>();
            if (player != null && player.TryGetComponent(out playerBounds))
                playerBounds.Respawned += ResetSurvivors;
        }

        private void OnDestroy()
        {
            if (playerBounds != null)
                playerBounds.Respawned -= ResetSurvivors;
        }

        public bool IsActiveFor(Vector2 target) =>
            (target - (Vector2)transform.position).sqrMagnitude <= activationRadius * activationRadius;

        public bool IsWithinPursuitZone(Vector2 target, float margin)
        {
            float radius = activationRadius + margin;
            Vector2 delta = target - (Vector2)transform.position;
            // Extend the engaged zone along the deck without stretching its height.
            delta.x -= Mathf.Clamp(delta.x, -westPursuitExtension, 0f);
            return delta.sqrMagnitude <= radius * radius;
        }

        public bool TryAttack(EncounterPirate member, double now) =>
            turns.TryAcquire(member, now, maximumAttackers);

        public void Release(EncounterPirate member) =>
            turns.Release(member, Time.timeAsDouble, attackInterval);

        public float ApproachSpeed(EncounterPirate member, Vector2 position, Vector2 delta)
        {
            if (Mathf.Abs(delta.x) > approachDistance)
                return 1f;

            foreach (var other in members)
            {
                if (other == null || other == member || !other.CanReceiveDamage)
                    continue;

                Vector2 offset = (Vector2)other.transform.position - position;
                if (Mathf.Abs(offset.y) < 0.4f && offset.x * Mathf.Sign(delta.x) > 0f
                    && Mathf.Abs(offset.x) < desiredSeparation)
                    return 0.65f;
            }

            return 1f;
        }

        private void ResetSurvivors()
        {
            if (run == null || run.State.Phase != RunPhase.Respawning)
                return;

            foreach (var member in members)
                if (member != null)
                    member.ReturnToEncounterStart();
        }
    }
}
