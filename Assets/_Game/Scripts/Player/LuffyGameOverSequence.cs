using Game.Cameras;
using UnityEngine;

namespace Game.Player
{
    public sealed class LuffyGameOverSequence : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float hitDuration = 0.18f;
        [SerializeField, Min(0.01f)] private float fallDuration = 0.55f;
        [SerializeField, Min(0f)] private float holdDuration = 1f;
        [SerializeField, Min(0f)] private float maximumSettleTime = 1.5f;
        [SerializeField, Min(0f)] private float fadeDuration = 0.30f;
        [SerializeField, Min(0f)] private float revealDuration = 0.30f;
        [SerializeField, Range(0f, 1f)] private float finalOpacity = 0.58f;

        private readonly DeathTimeline timeline = new();
        private Rigidbody2D body;
        private LuffyGroundCheck ground;
        private PrototypeMovementBounds bounds;
        private LuffyDeathPose pose;
        private DeathScreenFade fade;
        private float timeInFall;

        public DeathStage Stage => timeline.Stage;
        public int Starts { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            ground = GetComponent<LuffyGroundCheck>();
            bounds = GetComponent<PrototypeMovementBounds>();
            pose = GetComponent<LuffyDeathPose>();
            fade = GetComponent<DeathScreenFade>();
        }

        public void Begin(bool final)
        {
            if (!timeline.Begin(final))
                return;

            Starts++;
            timeInFall = 0f;
            fade.SetOpacity(0f);
            pose.Begin();
            pose.PauseAnimator();
            pose.Sample("DeathHit", 0f);
            if (final && Camera.main != null && Camera.main.TryGetComponent<FollowCamera2D>(out var follow))
                follow.FocusDefeat();
        }

        public void Tick(float delta)
        {
            DeathStage previous = Stage;
            switch (previous)
            {
                case DeathStage.Hit:
                    timeline.Advance(delta, hitDuration);
                    break;
                case DeathStage.Fall:
                    AdvanceFall(delta);
                    break;
                case DeathStage.Hold:
                    timeline.Advance(delta, holdDuration);
                    break;
                case DeathStage.FadeOut:
                    timeline.Advance(delta, fadeDuration);
                    break;
                case DeathStage.RespawnSupport:
                    timeline.Advance(delta, 2f * Time.fixedDeltaTime, HasSupport());
                    break;
                case DeathStage.Reveal:
                    timeline.Advance(delta, revealDuration);
                    break;
            }

            Present(previous);
        }

        private bool HasSupport() => body.linearVelocityY <= 0f && ground.HasSupport();

        private void AdvanceFall(float delta)
        {
            timeInFall += delta;
            bool supported = HasSupport();
            if (!supported && timeInFall >= maximumSettleTime)
            {
                body.position = bounds.LastSupportPosition;
                body.linearVelocity = Vector2.zero;
                supported = true;
            }

            timeline.AdvanceFall(delta, fallDuration, supported);
            if (Stage == DeathStage.Hold)
                body.linearVelocity = Vector2.zero;
        }

        private void Present(DeathStage previous)
        {
            switch (Stage)
            {
                case DeathStage.Hit:
                    pose.Sample("DeathHit", timeline.Progress(hitDuration));
                    break;
                case DeathStage.Fall:
                    pose.Sample("DeathFall", timeline.Progress(fallDuration));
                    break;
                case DeathStage.Hold:
                    pose.Sample("DeathIdle", timeline.Progress(holdDuration));
                    break;
                case DeathStage.FadeOut:
                    fade.SetOpacity(timeline.Progress(fadeDuration) * (timeline.IsFinal ? finalOpacity : 1f));
                    break;
                case DeathStage.RespawnSupport:
                    fade.SetOpacity(1f);
                    break;
                case DeathStage.Reveal:
                    pose.Sample("Respawn", timeline.Progress(revealDuration));
                    fade.SetOpacity(1f - timeline.Progress(revealDuration));
                    break;
                case DeathStage.Complete when previous != Stage:
                    fade.SetOpacity(timeline.IsFinal ? finalOpacity : 0f);
                    if (timeline.IsFinal)
                        pose.Freeze();
                    else
                        pose.Restore();
                    break;
            }
        }
    }
}
