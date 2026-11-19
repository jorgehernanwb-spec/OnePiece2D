using UnityEngine;

namespace Game.Player
{
    public sealed class DeathScreenFade : MonoBehaviour
    {
        public float Opacity { get; private set; }

        public void SetOpacity(float opacity) => Opacity = Mathf.Clamp01(opacity);

        private void OnGUI()
        {
            if (Opacity <= 0f || Event.current.type != EventType.Repaint)
                return;

            var color = GUI.color;
            int depth = GUI.depth;
            GUI.depth = 100;
            GUI.color = new Color(0f, 0f, 0f, Opacity);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = color;
            GUI.depth = depth;
        }
    }
}
