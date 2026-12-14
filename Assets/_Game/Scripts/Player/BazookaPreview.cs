using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(LuffyBazooka))]
    public sealed class BazookaPreview : MonoBehaviour
    {
        [SerializeField] private Camera previewCamera;
        private LuffyBazooka bazooka;
        private LuffyBazookaPresentation presentation;

        private void Awake()
        {
            bazooka = GetComponent<LuffyBazooka>();
            presentation = GetComponent<LuffyBazookaPresentation>();
        }

        private void OnGUI()
        {
            var panel = new Rect(Mathf.Max(12f, Screen.width - 240f), 164f, 228f, 72f);
            GUI.Box(panel, "Gomu Gomu no Bazooka");
            string control = bazooka.LaunchBinding.Replace("<Keyboard>/", "").ToUpperInvariant();
            GUI.Label(new Rect(panel.x + 12f, panel.y + 26f, 204f, 24f), $"{control}   ·   {PhaseLabel()}");

            if (bazooka.Phase == BazookaPhase.Idle || Event.current.type != EventType.Repaint)
                return;

            Color previous = GUI.color;
            GUI.color = new Color(0.88f, 0.63f, 1f);
            GUI.DrawTexture(new Rect(panel.x + 12f, panel.y + 55f, 204f * bazooka.PhaseProgress, 4f),
                Texture2D.whiteTexture);
            if (previewCamera != null && (presentation == null || presentation.Exposure == 0))
            {
                PaintArm(Vector2.up * 0.11f);
                PaintArm(Vector2.down * 0.11f);
                if (bazooka.Phase is BazookaPhase.Extension or BazookaPhase.Impact)
                {
                    GUI.color = new Color(1f, 0.35f, 0.25f, 0.35f);
                    Rect area = bazooka.ImpactArea;
                    PaintBetween(area.min, area.max, 0f);
                }
            }
            GUI.color = previous;
        }

        private string PhaseLabel() => bazooka.Phase switch
        {
            BazookaPhase.Preparation => "Preparación",
            BazookaPhase.Extension => "Extensión",
            BazookaPhase.Impact => "Impacto",
            BazookaPhase.Retraction => "Retracción",
            BazookaPhase.Recovery => "Recuperación",
            _ => "En espera"
        };

        private void PaintArm(Vector2 offset)
        {
            PaintBetween(bazooka.Shoulder + offset, bazooka.Fist + offset, 4f);
            PaintBetween(bazooka.Fist + offset, bazooka.Fist + offset, 9f);
        }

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
