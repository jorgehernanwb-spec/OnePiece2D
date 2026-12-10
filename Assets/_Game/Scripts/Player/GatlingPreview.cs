using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(LuffyGatlingGun))]
    public sealed class GatlingPreview : MonoBehaviour
    {
        [SerializeField] private Camera previewCamera;
        private LuffyGatlingGun gatling;
        private LuffyGatlingPresentation presentation;

        private void Awake()
        {
            gatling = GetComponent<LuffyGatlingGun>();
            presentation = GetComponent<LuffyGatlingPresentation>();
        }

        private void OnGUI()
        {
            var panel = new Rect(Mathf.Max(12f, Screen.width - 240f), 82f, 228f, 76f);
            GUI.Box(panel, "Gomu Gomu no Gatling Gun");
            string control = gatling.LaunchBinding.Replace("<Keyboard>/", "").ToUpperInvariant();
            string punch = gatling.Punch > 0
                ? $"   {gatling.Punch}/{gatling.PunchCount}   {(gatling.Arm == GatlingArm.Left ? "Izq." : "Der.")}"
                : "";
            GUI.Label(new Rect(panel.x + 12f, panel.y + 26f, 204f, 24f), $"{control}   ·   {PhaseLabel()}{punch}");

            if (Event.current.type != EventType.Repaint || gatling.Phase == GatlingPhase.Idle)
                return;

            Color previous = GUI.color;
            GUI.color = new Color(0.45f, 0.78f, 1f);
            GUI.DrawTexture(new Rect(panel.x + 12f, panel.y + 58f, 204f * gatling.PhaseProgress, 4f),
                Texture2D.whiteTexture);

            if (previewCamera != null && (presentation == null || presentation.Exposure == 0)
                && gatling.Phase is GatlingPhase.Windup or GatlingPhase.Impact)
            {
                Rect area = gatling.ImpactArea;
                Vector3 min = previewCamera.WorldToScreenPoint(area.min);
                Vector3 max = previewCamera.WorldToScreenPoint(area.max);
                GUI.color = gatling.Phase == GatlingPhase.Impact
                    ? new Color(1f, 0.36f, 0.16f, 0.45f) : new Color(0.45f, 0.78f, 1f, 0.22f);
                GUI.DrawTexture(Rect.MinMaxRect(min.x, Screen.height - max.y, max.x, Screen.height - min.y),
                    Texture2D.whiteTexture);
            }
            GUI.color = previous;
        }

        private string PhaseLabel() => gatling.Phase switch
        {
            GatlingPhase.Preparation => "Preparación",
            GatlingPhase.Windup => "Extensión",
            GatlingPhase.Impact => "Impacto",
            GatlingPhase.Recovery => "Recuperación",
            _ => "En espera"
        };
    }
}
