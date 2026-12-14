using Game.Combat;
using UnityEngine;
using static Game.Player.SpecialSpriteLayers;

namespace Game.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LuffyBazooka))]
    public sealed class LuffyBazookaPresentation : MonoBehaviour
    {
        private const float PixelsPerUnit = 192f;
        private const float BodyY = -0.9f;
        private const float PalmOffset = 17f;
        private const float PoseTolerance = 0.0001f;
        private enum ArmPose { Folded, Start, Long, Retract }

        // Coordinates in pixels on the right-facing body, from its top left.
        private static readonly Vector2[,] Shoulders =
        {
            { new(126, 143), new(150, 159) },
            { new(121, 143), new(146, 159) },
            { new(134, 143), new(157, 159) }
        };

        // Shoulder-to-wrist vectors in the authored arm sprites, with Y up.
        private static readonly Vector2[,] ArmSpans =
        {
            { new(-82, -38), new(-24, -36) },
            { new(124, 9), new(101, -13) },
            { new(585, 14), new(562, -11) },
            { new(340, 8), new(317, -11) }
        };

        [SerializeField] private Sprite[] bodies;
        [SerializeField] private Sprite[] leftArms;
        [SerializeField] private Sprite[] rightArms;
        [SerializeField] private Sprite[] leftPalms;
        [SerializeField] private Sprite[] rightPalms;

        private readonly SpriteRenderer[] arms = new SpriteRenderer[2];
        private readonly SpriteRenderer[] palms = new SpriteRenderer[2];
        private LuffyBazooka bazooka;
        private SpriteRenderer bodyLayer;

        internal bool IsPlaying => isActiveAndEnabled && bazooka.Phase != BazookaPhase.Idle;
        public int Exposure { get; private set; }

        private void Awake() => bazooka = GetComponent<LuffyBazooka>();

        internal void Present(SpriteRenderer source)
        {
            if (bodyLayer == null)
            {
                bodyLayer = Create(transform, "Bazooka Body");
                arms[0] = Create(transform, "Bazooka Left Arm");
                arms[1] = Create(transform, "Bazooka Right Arm");
                palms[0] = Create(transform, "Bazooka Left Palm");
                palms[1] = Create(transform, "Bazooka Right Palm");
            }

            var phase = bazooka.Phase;
            float progress = bazooka.PhaseProgress;
            Exposure = ExposureFor(phase, progress);
            int bodyPose = Exposure is 1 or 10 ? 0 : Exposure <= 4 ? 1 : Exposure == 11 ? 3 : 2;
            bool flip = bazooka.Facing < 0;
            Vector3 position = source.transform.localPosition;
            position.y = BodyY;
            Place(bodyLayer, source, bodies[bodyPose], position, flip, 0);
            if (Exposure == 11)
            {
                HideLimbs();
                return;
            }

            float reach = (bazooka.Fist.x - bazooka.Shoulder.x) * bazooka.Facing * PixelsPerUnit;
            float unfolding = phase == BazookaPhase.Preparation
                ? Mathf.Clamp01((progress - 0.84f) / 0.20f)
                : phase == BazookaPhase.Extension ? Mathf.Clamp01(0.8f + progress * 0.8f) : 1f;
            float foldedOffset = 83f * (1f - unfolding);
            if (phase == BazookaPhase.Preparation)
                foldedOffset *= Mathf.Min(1f, progress / 0.84f);

            bool pushing = Exposure >= 5 && Exposure <= 9;
            float offset = phase switch
            {
                BazookaPhase.Extension => PalmOffset * Mathf.Clamp01(progress * 4f),
                BazookaPhase.Impact => PalmOffset,
                BazookaPhase.Retraction => PalmOffset * Mathf.Min(1f, 2f * (1f - progress)),
                _ => 0f
            };

            for (int side = 0; side < arms.Length; side++)
            {
                Vector2 shoulder = Shoulders[bodyPose, side];
                float restingY = side == 0 ? 143f : 179f;
                float foldedY = side == 0 ? 181f : 195f;
                float extendedY = side == 0 ? 129f : 170f;
                float fold = phase == BazookaPhase.Preparation ? Mathf.Min(1f, progress / 0.84f) : 1f;
                float wristY = Mathf.Lerp(restingY, foldedY, fold * (1f - unfolding));
                if (phase != BazookaPhase.Preparation)
                    wristY = Mathf.Lerp(wristY, extendedY,
                        Mathf.InverseLerp(-0.2f * PixelsPerUnit, 3f * PixelsPerUnit, reach));
                var wrist = new Vector2(160f + reach - offset - (side == 0 ? foldedOffset : 0f), wristY);
                ArmPose variant = wrist.x < shoulder.x ? ArmPose.Folded
                    : Exposure == 9 ? ArmPose.Retract
                    : Exposure is 7 or 8 || (Exposure == 6 && progress >= 0.75f) ? ArmPose.Long
                    : ArmPose.Start;
                ShowPair(source, side, variant, shoulder, wrist, pushing, flip, position.z);
            }
        }

        internal static int ExposureFor(BazookaPhase phase, float progress)
        {
            progress += PoseTolerance;
            return phase switch
            {
                BazookaPhase.Preparation => progress < 0.48f ? 1 : progress < 0.84f ? 2 : 3,
                BazookaPhase.Extension => progress < 0.25f ? 4 : progress < 0.5f ? 5 : 6,
                BazookaPhase.Impact => 7,
                BazookaPhase.Retraction => progress < 0.5f ? 8 : 9,
                BazookaPhase.Recovery => progress < 0.14f / 0.30f ? 10 : 11,
                _ => 0
            };
        }

        private static Vector3 Position(Vector2 point, bool flip, float z) =>
            new((point.x - 160f) / PixelsPerUnit * (flip ? -1f : 1f),
                BodyY + (354f - point.y) / PixelsPerUnit, z);

        private void ShowPair(SpriteRenderer source, int side, ArmPose variant, Vector2 shoulder,
            Vector2 wrist, bool pushing, bool flip, float z)
        {
            int order = side == 0 ? -2 : 1;
            int pose = (int)variant;
            var arm = arms[side];
            Place(arm, source, (side == 0 ? leftArms : rightArms)[pose],
                Position(shoulder, flip, z), flip, order);

            // Fit the authored wrist vector to the endpoint while keeping the arm thickness
            // whenever the endpoint is far enough. Reflection also reverses the rotation.
            Vector2 authored = ArmSpans[pose, side];
            Vector2 target = new(wrist.x - shoulder.x, shoulder.y - wrist.y);
            float distance = target.magnitude;
            float scaleY = Mathf.Min(1f, 0.95f * distance / Mathf.Abs(authored.y));
            float vertical = authored.y * scaleY;
            float scaleX = Mathf.Sqrt(Mathf.Max(0f, target.sqrMagnitude - vertical * vertical)) / Mathf.Abs(authored.x);
            float rotation = Mathf.Atan2(target.y, target.x) - Mathf.Atan2(vertical, authored.x * scaleX);
            arm.transform.localScale = new Vector3(scaleX, scaleY, 1f);
            arm.transform.localRotation = Quaternion.Euler(0f, 0f, rotation * Mathf.Rad2Deg * (flip ? -1f : 1f));

            // Keep the rear arm behind the bodies and bring its open palm forward at contact.
            int palmOrder = pushing && side == 0 ? 3 : order + 1;
            Place(palms[side], source, (side == 0 ? leftPalms : rightPalms)[pushing ? 1 : 0],
                Position(wrist, flip, z), flip, palmOrder);
        }

        private void HideLimbs()
        {
            for (int side = 0; side < arms.Length; side++)
            {
                arms[side].enabled = false;
                palms[side].enabled = false;
            }
        }

        internal void Clear()
        {
            if (bodyLayer == null)
                return;
            Exposure = 0;
            bodyLayer.enabled = false;
            HideLimbs();
        }

        private void OnDisable() => Clear();

        private void OnDestroy()
        {
            if (bodyLayer == null)
                return;
            Destroy(bodyLayer.gameObject);
            for (int side = 0; side < arms.Length; side++)
            {
                Destroy(arms[side].gameObject);
                Destroy(palms[side].gameObject);
            }
        }
    }
}
