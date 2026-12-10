using UnityEngine;

namespace Game.Enemies
{
    public sealed class DeckEnemyObjective : MonoBehaviour
    {
        [SerializeField] private EncounterPirate enemy;
        [SerializeField] private PrototypeRun run;
        [SerializeField] private string waveId;
        [SerializeField] private string zoneId;

        private void OnEnable() => enemy.DefeatedOnGround += Complete;

        private void OnDisable() => enemy.DefeatedOnGround -= Complete;

        private void Complete(Vector2 _)
        {
            run.Progress.CompleteWave(waveId);
            run.Progress.CompleteZone(zoneId);
        }
    }
}
