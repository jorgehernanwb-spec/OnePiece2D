using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(LuffySpecialPowers))]
    public sealed class SpecialPowersPreview : MonoBehaviour
    {
        [SerializeField] private bool showTestSpending = true;
        private LuffySpecialPowers powers;

        private void Awake() => powers = GetComponent<LuffySpecialPowers>();

        private void OnGUI()
        {
            float energy = powers.Energy;
            GUILayout.BeginArea(new Rect(12f, Mathf.Max(232f, Screen.height - 164f), 340f, 152f), GUI.skin.box);
            GUILayout.Label($"Energía especial de Luffy   {energy:0.#} / {powers.MaximumEnergy:0.#}");
            Rect bar = GUILayoutUtility.GetRect(1f, 8f, GUILayout.ExpandWidth(true));
            Color previousColor = GUI.color;
            GUI.color = new Color(0.16f, 0.23f, 0.29f);
            GUI.DrawTexture(bar, Texture2D.whiteTexture);
            GUI.color = new Color(0.31f, 0.76f, 0.98f);
            bar.width *= Mathf.Clamp01(energy / powers.MaximumEnergy);
            GUI.DrawTexture(bar, Texture2D.whiteTexture);
            GUI.color = previousColor;

            DrawPower(SpecialPower.Pistol, "Pistol");
            DrawPower(SpecialPower.GatlingGun, "Gatling Gun");
            DrawPower(SpecialPower.Bazooka, "Bazooka");
            GUILayout.EndArea();
        }

        private void DrawPower(SpecialPower power, string label)
        {
            var status = powers.Inspect(power);
            string detail = !status.Unlocked ? "Bloqueado"
                : status.CooldownRemaining > 0d ? $"Recarga {status.CooldownRemaining:0.0} s"
                : status.UsesFinisherFunding ? "Reserva del remate"
                : status.Ready ? "Listo" : $"Faltan {status.EnergyShortfall:0.#} PE";

            GUILayout.BeginHorizontal();
            GUILayout.Label($"{label}   {status.Cost:0.#} PE   {detail}");
            if (showTestSpending)
            {
                bool previousEnabled = GUI.enabled;
                GUI.enabled = previousEnabled && powers.CanLaunch && status.Ready;
                if (GUILayout.Button("Gasto de prueba", GUILayout.Width(106f)))
                    powers.TryCommitLaunch(power);
                GUI.enabled = previousEnabled;
            }
            GUILayout.EndHorizontal();
        }
    }
}
