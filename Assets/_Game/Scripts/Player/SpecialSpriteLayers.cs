using UnityEngine;

namespace Game.Player
{
    internal static class SpecialSpriteLayers
    {
        internal static SpriteRenderer Create(Transform parent, string name)
        {
            var layer = new GameObject(name).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(parent, false);
            return layer;
        }

        internal static void Place(SpriteRenderer layer, SpriteRenderer source, Sprite sprite,
            Vector3 position, bool flip, int order)
        {
            layer.sharedMaterial = source.sharedMaterial;
            layer.sortingLayerID = source.sortingLayerID;
            layer.sortingOrder = source.sortingOrder + order;
            layer.color = source.color;
            layer.sprite = sprite;
            layer.flipX = flip;
            layer.transform.localPosition = position;
            layer.enabled = true;
        }
    }
}
