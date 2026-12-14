using Game.Combat;
using UnityEngine;
using static Game.Player.SpecialSpriteLayers;

namespace Game.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LuffyGatlingGun))]
    public sealed class LuffyGatlingPresentation : MonoBehaviour
    {
        private const float PixelsPerUnit = 192f;
        private const float BodyY = -0.9f;
        private const float ShoulderX = 3f;
        private const float CuffOverlap = 10f;
        private const float LongReach = 355f;
        private const float RelayDuration = 2f / 3f;
        private const float FinalRetraction = 1f / 3f;

        private enum Pose { Ready, Short, Medium, Long, Relay, Retract }
        private static readonly int[] Reach = { 53, 77, 205, 355, 164, 96 };

        [SerializeField] private Sprite preparation;
        [SerializeField] private Sprite leftLead;
        [SerializeField] private Sprite rightLead;
        [SerializeField] private Sprite recovery;
        [SerializeField] private Sprite[] leftArms;
        [SerializeField] private Sprite[] rightArms;
        [SerializeField] private Sprite leftFist;
        [SerializeField] private Sprite rightFist;

        private readonly SpriteRenderer[] arms = new SpriteRenderer[2];
        private readonly SpriteRenderer[] fists = new SpriteRenderer[2];
        private LuffyGatlingGun gatling;
        private Rigidbody2D root;
        private SpriteRenderer bodyLayer;

        internal bool IsPlaying => isActiveAndEnabled && gatling.Phase != GatlingPhase.Idle;
        public int Exposure { get; private set; }

        private void Awake()
        {
            gatling = GetComponent<LuffyGatlingGun>();
            root = GetComponent<Rigidbody2D>();
        }

        internal void Present(SpriteRenderer source)
        {
            if (bodyLayer == null)
            {
                bodyLayer = Create(transform, "Gatling Body");
                arms[0] = Create(transform, "Gatling Left Arm");
                arms[1] = Create(transform, "Gatling Right Arm");
                fists[0] = Create(transform, "Gatling Left Fist");
                fists[1] = Create(transform, "Gatling Right Fist");
            }

            var phase = gatling.Phase;
            float progress = gatling.PhaseProgress;
            int active = (int)gatling.Arm;
            int outgoing = 1 - active;
            bool retracting = phase == GatlingPhase.Recovery && progress < FinalRetraction;
            Exposure = phase switch
            {
                GatlingPhase.Preparation => 1,
                GatlingPhase.Windup => 2 * gatling.Punch,
                GatlingPhase.Impact => 2 * gatling.Punch + 1,
                _ => 2 * gatling.PunchCount + (retracting ? 2 : 3)
            };

            Sprite body = phase == GatlingPhase.Preparation ? preparation
                : phase == GatlingPhase.Recovery && !retracting ? recovery
                : active == 0 ? leftLead : rightLead;
            var position = source.transform.localPosition;
            position.y = BodyY;
            bool flip = gatling.Facing < 0;
            Place(bodyLayer, source, body, position, flip, 0);
            HideArm(0);
            HideArm(1);
            if (phase == GatlingPhase.Preparation || (phase == GatlingPhase.Recovery && !retracting))
                return;

            Rect area = gatling.ImpactArea;
            float maximum = Mathf.Abs((flip ? area.xMin : area.xMax) - root.position.x) * PixelsPerUnit;
            float impactY = area.center.y - root.position.y;
            if (phase == GatlingPhase.Windup)
            {
                if (gatling.Punch > 1 && progress < RelayDuration)
                {
                    float relay = progress / RelayDuration;
                    float reach = Mathf.Lerp(maximum, Reach[(int)Pose.Retract], relay);
                    float previousHeight = ShoulderY(outgoing) + FullExtensionDelta(outgoing);
                    ShowArm(source, outgoing, reach > 240f ? Pose.Long : Pose.Relay, reach,
                        Mathf.Lerp(previousHeight, ShoulderY(outgoing), relay), flip, -2, 1f - relay);
                    // The cuff can recede behind Luffy while the next fist takes the lead.
                    fists[outgoing].enabled = false;
                }

                float reachIn = Mathf.Lerp(Reach[(int)Pose.Ready], maximum, progress);
                Pose pose = progress < 1f / 3f ? Pose.Ready : progress < 2f / 3f ? Pose.Short : Pose.Medium;
                ShowArm(source, active, pose, reachIn, Mathf.Lerp(ShoulderY(active), impactY, progress), flip, 1);
            }
            else if (phase == GatlingPhase.Impact)
                ShowArm(source, active, Pose.Long, maximum, impactY, flip, 1);
            else
            {
                float retract = progress / FinalRetraction;
                ShowArm(source, active, retract < 0.5f ? Pose.Long : Pose.Retract,
                    Mathf.Lerp(maximum, Reach[(int)Pose.Retract], retract),
                    Mathf.Lerp(impactY, ShoulderY(active), retract), flip, 1);
            }
        }

        private static float ShoulderY(int side) => BodyY + (354f - (side == 0 ? 149f : 158f)) / PixelsPerUnit;
        private static float FullExtensionDelta(int side) => (side == 0 ? 6f : -16f) / PixelsPerUnit;

        private void ShowArm(SpriteRenderer source, int side, Pose pose, float reach, float wristY,
            bool flip, int order, float opacity = 1f)
        {
            int variant = (int)pose;
            float direction = flip ? -1f : 1f;
            float shoulderY = ShoulderY(side);
            float z = source.transform.localPosition.z;
            Place(arms[side], source, (side == 0 ? leftArms : rightArms)[variant],
                new Vector3(direction * ShoulderX / PixelsPerUnit, shoulderY, z), flip, order);
            // Keep the shoulder at its authored pivot; the small rotation compensates for the
            // difference between the drawn wrist slope and the desired endpoint height.
            float authoredDeltaY = Mathf.Round(FullExtensionDelta(side) * PixelsPerUnit * Reach[variant] / LongReach);
            float span = reach - ShoulderX;
            float dx = (variant == (int)Pose.Long ? LongReach : Reach[variant]) - ShoulderX;
            float dy = (wristY - shoulderY) * PixelsPerUnit;
            float slope = (dy - authoredDeltaY) / span;
            arms[side].transform.localRotation = Quaternion.Euler(0f, 0f, direction * Mathf.Atan(slope) * Mathf.Rad2Deg);
            arms[side].transform.localScale = new Vector3((span - CuffOverlap) / (dx - CuffOverlap), 1f, 1f);
            Place(fists[side], source, side == 0 ? leftFist : rightFist,
                new Vector3(direction * reach / PixelsPerUnit, wristY, z), flip, order + 1);

            Color color = source.color;
            color.a *= opacity;
            arms[side].color = color;
            fists[side].color = color;
        }

        private void HideArm(int side)
        {
            arms[side].enabled = false;
            fists[side].enabled = false;
        }

        internal void Clear()
        {
            if (bodyLayer == null)
                return;
            Exposure = 0;
            bodyLayer.enabled = false;
            HideArm(0);
            HideArm(1);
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
                Destroy(fists[side].gameObject);
            }
        }
    }
}
