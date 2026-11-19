using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    public sealed class ElasticKickPresentation : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Sprite impactFrame;
        [SerializeField] private ElasticAirKick kick;
        private SpriteRenderer torso;
        private SpriteRenderer shin;
        private SpriteRenderer foot;

        public bool IsVisible => torso != null && torso.enabled;
        public float VisibleToeY => foot != null ? foot.bounds.min.y : 0f;

        public void Present(bool playingAttack)
        {
            if (!playingAttack || !kick.IsExtended)
            {
                Clear();
                return;
            }

            EnsureLayers();
            float length = kick.GetRenderedReach(visual.transform.position.y);
            float footLength = Mathf.Min(length, ElasticAirKick.FootHeight);
            float shinLength = Mathf.Max(0f, length - footLength);
            float facing = visual.flipX ? -1f : 1f;
            float x = (125f - 160f) / ElasticAirKick.PixelsPerUnit * facing;
            float top = ElasticAirKick.LegTop;

            Place(torso, 0f, top, 1f);
            Place(shin, x, top, shinLength / ((172f - 90f) / ElasticAirKick.PixelsPerUnit));
            Place(foot, x, top - shinLength, footLength / ElasticAirKick.FootHeight);
            visual.forceRenderingOff = true;
        }

        private void EnsureLayers()
        {
            if (torso != null)
                return;
            torso = CreateLayer("Elastic Kick Torso", new Rect(0f, 172f, 320f, 212f), new Vector2(0.5f, 0f), 1);
            shin = CreateLayer("Elastic Kick Shin", new Rect(125f, 90f, 125f, 82f), Vector2.up, 0);
            foot = CreateLayer("Elastic Kick Foot", new Rect(125f, 52f, 125f, 38f), Vector2.up, 0);
        }

        private SpriteRenderer CreateLayer(string objectName, Rect rect, Vector2 pivot, int order)
        {
            var layer = new GameObject(objectName).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(visual.transform, false);
            layer.sprite = Sprite.Create(impactFrame.texture, rect, pivot, ElasticAirKick.PixelsPerUnit,
                0, SpriteMeshType.FullRect);
            layer.sharedMaterial = visual.sharedMaterial;
            layer.sortingLayerID = visual.sortingLayerID;
            layer.sortingOrder = visual.sortingOrder + order;
            return layer;
        }

        private void Place(SpriteRenderer layer, float x, float y, float scaleY)
        {
            layer.transform.localPosition = new Vector3(x, y, 0f);
            layer.transform.localScale = new Vector3(1f, scaleY, 1f);
            layer.flipX = visual.flipX;
            layer.color = visual.color;
            layer.enabled = scaleY > 0f;
        }

        private void Clear()
        {
            if (!IsVisible)
                return;

            torso.enabled = false;
            shin.enabled = false;
            foot.enabled = false;
            visual.forceRenderingOff = false;
        }

        private void OnDisable() => Clear();

        private void OnDestroy()
        {
            if (torso == null)
                return;
            foreach (var layer in new[] { torso, shin, foot })
            {
                Destroy(layer.sprite);
                Destroy(layer.gameObject);
            }
        }
    }
}
