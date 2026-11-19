using System.Collections.Generic;
using UnityEngine;

namespace Game.Player
{
    public sealed class HatSpritePresentation : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Sprite[] combatWalkFrames;
        [SerializeField] private Sprite combatCrouch;
        [SerializeField] private Sprite combatRise;
        [SerializeField] private Sprite combatFall;

        // The source sheets share a canvas, with 30 px between its bottom and the soles.
        private const float WaistRow = 148f;
        private const float GroundPivotRow = 30f;
        private readonly Dictionary<Sprite, Sprite> tops = new();
        private readonly Dictionary<Sprite, Sprite> legs = new();
        private SpriteRenderer upper;
        private SpriteRenderer lower;
        private float walkDistance;

        public float WalkingPhase => Mathf.Repeat(walkDistance * 3f / combatWalkFrames.Length, 1f);
        public SpriteRenderer BackPoseRenderer => lower != null && lower.enabled && !upper.enabled ? lower : null;
        public bool IsLayered => upper != null && upper.enabled && lower.enabled;

        public void SetWalkPhase(float normalizedTime)
        {
            walkDistance = Mathf.Repeat(normalizedTime, 1f) * combatWalkFrames.Length / 3f;
        }

        public void Present(bool fittingHat, bool walking, float distance, bool backPose,
            bool crouching, bool rising)
        {
            walkDistance += Mathf.Abs(distance);
            if (fittingHat && walking && visual.sprite != null)
            {
                EnsureLayers();
                int frame = Mathf.FloorToInt(walkDistance * 3f) % combatWalkFrames.Length;
                SetLayer(lower, Slice(combatWalkFrames[frame], false), 0f);
                SetLayer(upper, Slice(visual.sprite, true), (WaistRow - GroundPivotRow) / visual.sprite.pixelsPerUnit);
                visual.forceRenderingOff = true;
                return;
            }

            if (backPose)
            {
                EnsureLayers();
                SetLayer(lower, crouching ? combatCrouch : rising ? combatRise : combatFall, 0f);
                lower.transform.localPosition = new Vector3(0f, -0.9f - visual.transform.localPosition.y, 0f);
                upper.enabled = false;
                visual.forceRenderingOff = true;
                return;
            }

            ClearLayers();
        }

        private void ClearLayers()
        {
            if (upper == null)
                return;
            upper.enabled = false;
            lower.enabled = false;
            visual.forceRenderingOff = false;
        }

        private void EnsureLayers()
        {
            if (upper != null)
                return;

            upper = CreateRenderer("Hat Upper Body", visual.sortingOrder + 1);
            lower = CreateRenderer("Hat Lower Body", visual.sortingOrder);
        }

        private SpriteRenderer CreateRenderer(string objectName, int order)
        {
            var layer = new GameObject(objectName).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(visual.transform, false);
            layer.sharedMaterial = visual.sharedMaterial;
            layer.sortingLayerID = visual.sortingLayerID;
            layer.sortingOrder = order;
            layer.enabled = false;
            return layer;
        }

        private void SetLayer(SpriteRenderer layer, Sprite sprite, float height)
        {
            layer.transform.localPosition = new Vector3(0f, height, 0f);
            layer.sprite = sprite;
            layer.color = visual.color;
            layer.flipX = visual.flipX;
            layer.enabled = true;
        }

        private Sprite Slice(Sprite source, bool top)
        {
            var slices = top ? tops : legs;
            if (slices.TryGetValue(source, out var result))
                return result;

            var rect = source.rect;
            if (top)
            {
                rect.y += WaistRow;
                rect.height -= WaistRow;
            }
            else
            {
                rect.height = WaistRow;
            }

            float pivotY = top ? 0f : GroundPivotRow / WaistRow;
            result = Sprite.Create(source.texture, rect, new Vector2(0.5f, pivotY),
                source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            slices.Add(source, result);
            return result;
        }

        private void OnDisable() => ClearLayers();

        private void OnDestroy()
        {
            foreach (var sprite in tops.Values)
                Destroy(sprite);
            foreach (var sprite in legs.Values)
                Destroy(sprite);
            if (upper != null)
                Destroy(upper.gameObject);
            if (lower != null)
                Destroy(lower.gameObject);
        }
    }
}
