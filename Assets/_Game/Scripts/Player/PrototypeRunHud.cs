using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    public sealed class PrototypeRunHud : MonoBehaviour
    {
        private PrototypeRun run;
        private LuffyDefense player;

        private void Awake()
        {
            run = GetComponent<PrototypeRun>();
            player = GetComponent<LuffyDefense>();
        }

        private void OnGUI()
        {
            const float width = 210f;
            GUI.Box(new Rect(16f, 16f, width + 16f, 114f), "");
            string lives = new string('●', run.State.Lives) + new string('○', RunState.StartingLives - run.State.Lives);
            GUI.Label(new Rect(24f, 18f, width, 20f), $"Vidas   {lives}   {run.State.Lives}/{RunState.StartingLives}");
            GUI.Label(new Rect(24f, 39f, width, 20f),
                $"Vida {player.Health:0}    Defensa {Mathf.CeilToInt(player.Stamina)}");

            var previous = GUI.color;
            GUI.color = player.IsBroken ? Color.red : Color.green;
            GUI.DrawTexture(new Rect(24f, 62f, width * player.Stamina / player.MaximumStamina, 7f), Texture2D.whiteTexture);
            GUI.color = new Color(0.9f, 0.32f, 0.32f);
            GUI.DrawTexture(new Rect(24f, 73f, width * player.Health / player.MaximumHealth, 7f), Texture2D.whiteTexture);
            GUI.color = previous;

            string impact = player.LastImpact switch
            {
                DefenseImpact.Blocked => "bloqueo",
                DefenseImpact.Rear => "por detrás",
                DefenseImpact.Broken => "ruptura",
                DefenseImpact.Direct => "daño directo",
                _ => "sin impacto",
            };
            string status = run.State.Phase == RunPhase.Respawning ? "Reapareciendo…"
                : player.IsInvulnerable ? "Protección temporal"
                : $"Guardia: {(player.IsGuarding ? "activa" : "inactiva")} · {impact}";
            GUI.Label(new Rect(24f, 82f, width, 21f), status);
            GUI.Label(new Rect(24f, 103f, width, 20f), "F6 Puño   F7 Espada   F8 Bala");

            if (run.State.Phase is RunPhase.GameOver or RunPhase.Restarting)
            {
                var panel = new Rect((Screen.width - 220f) * 0.5f, Screen.height * 0.35f, 220f, 70f);
                GUI.Box(panel, "GAME OVER");
                GUI.Label(new Rect(panel.x + 38f, panel.y + 32f, 160f, 24f), "Pulsa R para reiniciar");
            }
        }
    }
}
