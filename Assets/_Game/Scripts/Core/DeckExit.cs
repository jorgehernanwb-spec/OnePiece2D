using Game.Combat;
using Game.Enemies;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

using Game.Audio;

namespace Game
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class DeckExit : MonoBehaviour
    {
        [SerializeField] private string destination;
        [SerializeField] private PrototypeRun run;
        [SerializeField] private string waveId = PrototypeEncounterProgress.DeckWave;
        [SerializeField] private string lockedMessage = "Derrota a los tres espadachines para abrir la salida";

        private SpriteRenderer marker;
        private DeckEnemyObjective objective;
        private LuffyMotor motor;
        private LuffyCombat combat;
        private Collider2D area;
        private Collider2D playerCollider;
        private bool wasOpen;

        public bool IsOpen => run.Progress.IsWaveComplete(waveId);

        private void Awake()
        {
            marker = GetComponent<SpriteRenderer>();
            objective = GetComponent<DeckEnemyObjective>();
            area = GetComponent<BoxCollider2D>();
            motor = run.GetComponent<LuffyMotor>();
            combat = run.GetComponent<LuffyCombat>();
            playerCollider = run.GetComponent<BoxCollider2D>();
            wasOpen = IsOpen;
        }

        private void Update()
        {
            if (ShipMenus.IsPaused)
                return;
            bool open = IsOpen;
            if (open && !wasOpen)
                ShipAudio.Play(ShipCue.ExitOpen, this);
            wasOpen = open;
            marker.color = open ? new Color(0.35f, 0.78f, 0.60f, 0.85f)
                : new Color(0.78f, 0.43f, 0.32f, 0.65f);
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.eKey.wasPressedThisFrame || !open
                || !motor.IsGrounded || combat.IsAttacking || !area.Distance(playerCollider).isOverlapped)
                return;
            if (run.TryAdvance(destination))
                ShipAudio.Play(ShipCue.Exit, this);
        }

        private void OnGUI()
        {
            if (run.State.Phase != RunPhase.Playing)
                return;
            string message = run.IsLoading ? "Pasando al siguiente tramo…"
                : IsOpen ? "Salida abierta · acércate al paso verde y pulsa E"
                : objective != null && objective.IsWaitingForReinforcements ? "Refuerzos en camino…"
                : objective != null ? $"{lockedMessage} ({objective.DefeatedCount}/{objective.RequiredCount})"
                : lockedMessage;
            GUI.Box(new Rect(16f, Screen.height - 47f, 385f, 32f), message);
        }
    }
}
