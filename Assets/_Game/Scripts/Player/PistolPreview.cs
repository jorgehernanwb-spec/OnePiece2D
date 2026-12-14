using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(LuffyPistol))]
    public sealed class PistolPreview : MonoBehaviour
    {
        [SerializeField] private Camera previewCamera;
        private LuffyPistol pistol;
        private LuffyPistolPresentation presentation;

        private void Awake()
        {
            pistol = GetComponent<LuffyPistol>();
            presentation = GetComponent<LuffyPistolPresentation>();
        }

        private void OnGUI()
        {
            var panel = new Rect(Mathf.Max(12f, Screen.width - 240f), 12f, 228f, 64f);
            GUI.Box(panel, "Gomu Gomu no Pistol");
            string control = pistol.LaunchBinding.Replace("<Keyboard>/", "").ToUpperInvariant();
            GUI.Label(new Rect(panel.x + 12f, panel.y + 26f, 204f, 24f), $"{control}   ·   {PhaseLabel()}");

            if (previewCamera == null || pistol.Phase == PistolPhase.Idle || Event.current.type != EventType.Repaint)
                return;
            if (presentation != null && presentation.Exposure != 0)
                return;

            Color previous = GUI.color;
            if (pistol.Phase == PistolPhase.Impact)
            {
                GUI.color = new Color(1f, 0.32f, 0.2f, 0.35f);
                Rect area = pistol.ImpactArea;
                PaintBetween(area.min, area.max, 0f);
            }
            GUI.color = new Color(1f, 0.78f, 0.24f);
            PaintBetween(pistol.Shoulder, pistol.Fist, 4f);
            PaintBetween(pistol.Fist, pistol.Fist, 10f);
            GUI.color = previous;
        }

        private string PhaseLabel() => pistol.Phase switch
        {
            PistolPhase.Preparation => "Preparación",
            PistolPhase.Extension => "Extensión",
            PistolPhase.Impact => "Impacto",
            PistolPhase.Retraction => "Retracción",
            PistolPhase.Recovery => "Recuperación",
            _ => "En espera"
        };

        private void PaintBetween(Vector2 first, Vector2 second, float minimumPixels)
        {
            Vector3 a = previewCamera.WorldToScreenPoint(first);
            Vector3 b = previewCamera.WorldToScreenPoint(second);
            Vector2 size = new(Mathf.Max(minimumPixels, Mathf.Abs(b.x - a.x)),
                Mathf.Max(minimumPixels, Mathf.Abs(b.y - a.y)));
            Vector2 center = new((a.x + b.x) * 0.5f, Screen.height - (a.y + b.y) * 0.5f);
            GUI.DrawTexture(new Rect(center - size * 0.5f, size), Texture2D.whiteTexture);
        }
    }
}
