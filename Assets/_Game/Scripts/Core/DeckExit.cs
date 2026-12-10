using Game.Combat;
using Game.Enemies;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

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
        private LuffyMotor motor;
        private LuffyCombat combat;
        private Collider2D area;
        private Collider2D playerCollider;

        public bool IsOpen => run.Progress.IsWaveComplete(waveId);

        private void Awake()
        {
            marker = GetComponent<SpriteRenderer>();
            area = GetComponent<BoxCollider2D>();
            motor = run.GetComponent<LuffyMotor>();
            combat = run.GetComponent<LuffyCombat>();
            playerCollider = run.GetComponent<BoxCollider2D>();
        }

        private void Update()
        {
            marker.color = IsOpen ? new Color(0.35f, 0.78f, 0.60f, 0.85f)
                : new Color(0.78f, 0.43f, 0.32f, 0.65f);
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.eKey.wasPressedThisFrame || !IsOpen
                || !motor.IsGrounded || combat.IsAttacking || !area.Distance(playerCollider).isOverlapped)
                return;
            run.TryAdvance(destination);
        }

        private void OnGUI()
        {
            if (run.State.Phase != RunPhase.Playing)
                return;
            string message = run.IsLoading ? "Pasando al siguiente tramo…"
                : IsOpen ? "Salida abierta · acércate al paso verde y pulsa E"
                : lockedMessage;
            GUI.Box(new Rect(16f, Screen.height - 47f, 385f, 32f), message);
        }
    }
}
