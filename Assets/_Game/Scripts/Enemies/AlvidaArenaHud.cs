using Game.Combat;
using Game.Player;
using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(AlvidaBoss))]
    public sealed class AlvidaArenaHud : MonoBehaviour
    {
        [SerializeField] private LuffySpecialPowers powers;
        private AlvidaBoss boss;

        private void Awake() => boss = GetComponent<AlvidaBoss>();

        private void OnGUI()
        {
            string status = boss.State switch
            {
                AlvidaBossState.Phase1 => "Fase 1",
                AlvidaBossState.Phase2Transition => "Alvida se prepara",
                AlvidaBossState.Phase2 => "Fase 2",
                AlvidaBossState.Vulnerable => powers.NextRequiredPower switch
                {
                    SpecialPower.Pistol => "Vulnerable · usa L (Pistol) primero",
                    SpecialPower.GatlingGun => "Vulnerable · usa I (Gatling) primero",
                    _ => "Vulnerable · remata con U (Bazooka)"
                },
                _ => "Derrotada"
            };
            var panel = new Rect(Mathf.Max(16f, Screen.width - 286f), 16f, 270f, 72f);
            GUI.Box(panel, "");
            GUI.Label(new Rect(panel.x + 8f, 20f, 250f, 20f), $"Alvida   {boss.Health:0.#}/{boss.MaximumHealth:0.#} HP");
            GUI.Label(new Rect(panel.x + 8f, 41f, 250f, 20f), status);
            var color = GUI.color;
            GUI.color = new Color(0.92f, 0.34f, 0.25f);
            GUI.DrawTexture(new Rect(panel.x + 8f, 67f, 254f * (boss.Health / boss.MaximumHealth), 8f),
                Texture2D.whiteTexture);
            GUI.color = color;
        }
    }
}
