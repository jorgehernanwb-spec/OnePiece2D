using UnityEngine;
using UnityEngine.UI;

using Game.Audio;

namespace Game.Player
{
    internal sealed class StoryPanel
    {
        private readonly RectTransform panel;
        private readonly Text title;
        private readonly Text line;

        internal StoryPanel(Transform owner)
        {
            panel = new GameObject("Story Panel", typeof(RectTransform), typeof(Canvas), typeof(Image))
                .GetComponent<RectTransform>();
            panel.SetParent(owner, false);
            panel.sizeDelta = new Vector2(640f, 100f);
            var canvas = panel.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;
            panel.GetComponent<Image>().color = new Color(0.055f, 0.075f, 0.105f, 0.96f);
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            title = CreateText("Title", font, 22, 21f, new Color(1f, 0.8f, 0.44f));
            line = CreateText("Line", font, 25, -17f, Color.white);
            panel.gameObject.SetActive(false);
        }

        internal void Show(string heading, string message)
        {
            title.text = heading;
            line.text = message;
            panel.gameObject.SetActive(true);
            ShipAudio.Play(ShipCue.Dialogue, panel);
        }

        internal void Hide() => panel.gameObject.SetActive(false);

        internal void Place(Camera camera, float viewportY = 0.135f, float viewportWidth = 640f / 704f)
        {
            float height = 2f * camera.orthographicSize;
            float scale = Mathf.Min(height / 580f, height * camera.aspect * viewportWidth / panel.rect.width);
            panel.localScale = Vector3.one * scale;
            panel.SetPositionAndRotation(camera.ViewportToWorldPoint(new Vector3(0.5f, viewportY, 2f)),
                camera.transform.rotation);
        }

        private Text CreateText(string name, Font font, int size, float y, Color color)
        {
            var text = new GameObject(name, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            text.rectTransform.SetParent(panel, false);
            text.rectTransform.sizeDelta = new Vector2(608f, 36f);
            text.rectTransform.anchoredPosition = new Vector2(0f, y);
            text.font = font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            return text;
        }
    }
}
