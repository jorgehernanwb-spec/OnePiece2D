using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LuffyPistol))]
    public sealed class LuffyPistolPresentation : MonoBehaviour
    {
        private const float PixelsPerUnit = 192f;
        private const float ShoulderX = 3f / PixelsPerUnit;
        private const float CombatBodyY = -0.9f;
        private const float WristOverlapPixels = 8f;
        private static readonly int[] AuthoredReachPixels = { 31, 323, 614, 614, 614, 353 };

        [SerializeField] private Sprite[] bodies;
        [SerializeField] private Sprite[] arms;
        [SerializeField] private Sprite[] fists;

        private LuffyPistol pistol;
        private Rigidbody2D root;
        private SpriteRenderer bodyLayer;
        private SpriteRenderer armLayer;
        private SpriteRenderer fistLayer;

        internal bool IsPlaying => isActiveAndEnabled && pistol.Phase != PistolPhase.Idle;
        public int Exposure { get; private set; }
        public bool HasExtendedLayers => armLayer != null && armLayer.enabled && fistLayer.enabled;

        private void Awake()
        {
            pistol = GetComponent<LuffyPistol>();
            root = GetComponent<Rigidbody2D>();
        }

        internal void Present(SpriteRenderer source)
        {
            if (bodyLayer == null)
            {
                bodyLayer = CreateLayer("Pistol Body");
                armLayer = CreateLayer("Pistol Arm");
                fistLayer = CreateLayer("Pistol Fist");
            }

            Exposure = ExposureFor(pistol.Phase, pistol.PhaseProgress);
            var position = source.transform.localPosition;
            position.y = CombatBodyY;
            bool flip = pistol.Facing < 0;
            Place(bodyLayer, source, bodies[Exposure - 1], position, flip, 0);

            bool extended = Exposure >= 3 && Exposure <= 8;
            armLayer.enabled = extended;
            fistLayer.enabled = extended;
            if (extended)
            {
                int index = Exposure - 3;
                Vector2 fist = pistol.Fist;
                float reach = Mathf.Abs(fist.x - pistol.Shoulder.x);
                float axisY = fist.y - root.position.y;
                Place(armLayer, source, arms[index],
                    new Vector3(pistol.Facing * ShoulderX, axisY, position.z), flip, 1);
                armLayer.transform.localScale = new Vector3(
                    (reach * PixelsPerUnit - ShoulderX * PixelsPerUnit - WristOverlapPixels)
                    / (AuthoredReachPixels[index] - ShoulderX * PixelsPerUnit - WristOverlapPixels), 1f, 1f);
                Place(fistLayer, source, fists[index],
                    new Vector3(pistol.Facing * reach, axisY, position.z), flip, 2);
            }

        }

        internal static int ExposureFor(PistolPhase phase, float progress) => phase switch
        {
            PistolPhase.Preparation => progress < 0.10f / 0.18f ? 1 : 2,
            PistolPhase.Extension => progress < 0.5f ? 3 : 4,
            PistolPhase.Impact => progress < 0.5f ? 5 : 6,
            PistolPhase.Retraction => progress < 0.5f ? 7 : 8,
            PistolPhase.Recovery => 9,
            _ => 0
        };

        private SpriteRenderer CreateLayer(string objectName)
        {
            var layer = new GameObject(objectName).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(transform, false);
            return layer;
        }

        private static void Place(SpriteRenderer layer, SpriteRenderer source, Sprite sprite,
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

        internal void Clear()
        {
            if (bodyLayer == null)
                return;

            Exposure = 0;
            bodyLayer.enabled = false;
            armLayer.enabled = false;
            fistLayer.enabled = false;
        }

        private void OnDisable() => Clear();

        private void OnDestroy()
        {
            if (bodyLayer == null)
                return;
            Destroy(bodyLayer.gameObject);
            Destroy(armLayer.gameObject);
            Destroy(fistLayer.gameObject);
        }
    }
}
