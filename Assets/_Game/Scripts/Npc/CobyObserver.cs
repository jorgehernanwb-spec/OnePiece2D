using UnityEngine;

namespace Game.Npc
{
    public enum ObserverState { Idle, Follow, Observe, Scared, Jump, Fall, Land }

    [RequireComponent(typeof(ObserverMotor), typeof(NearbyCombat))]
    public sealed class CobyObserver : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float idealDistance = 2.5f;
        [SerializeField, Min(0.1f)] private float minimumDistance = 2f;
        [SerializeField, Min(0.1f)] private float followThreshold = 3f;
        [SerializeField, Min(0.1f)] private float catchUpDistance = 4f;
        [SerializeField, Min(1f)] private float catchUpMultiplier = 1.25f;
        [SerializeField, Min(0f)] private float observeHold = 0.8f;
        [SerializeField, Min(0f)] private float scareHold = 0.65f;
        [SerializeField, Min(0f)] private float minimumCoverTime = 0.75f;
        [SerializeField, Min(0.02f)] private float landDuration = 0.32f;
        private float dangerUntil;
        private float coverUntil;
        private float observeUntil;
        private float landedAt;
        private float nextRouteProbe;
        private bool following;
        private bool rejectedRoute;
        private Vector2 rejectedStart;
        private Vector2 rejectedTarget;
        private ObserverMotor motor;
        private NearbyCombat combat;
        private ObserverPresentation presentation;

        public ObserverState State { get; private set; }
        public float LastDangerTime { get; private set; } = float.NegativeInfinity;
        public float FollowDestination { get; private set; }
        public bool RouteRejected => rejectedRoute;

        private void Awake()
        {
            motor = GetComponent<ObserverMotor>();
            combat = GetComponent<NearbyCombat>();
            presentation = GetComponentInChildren<ObserverPresentation>();
        }

        private void FixedUpdate()
        {
            float now = Time.fixedTime;
            if (UpdateTraversal(now))
                return;

            combat.Scan(motor.Position, State == ObserverState.Scared, out bool observe, out float playerX,
                out bool danger, out float dangerX);
            if (observe)
                observeUntil = now + observeHold;
            if (danger)
            {
                if (State != ObserverState.Scared)
                    coverUntil = now + minimumCoverTime;
                State = ObserverState.Scared;
                LastDangerTime = now;
                dangerUntil = now + scareHold;
                motor.Face(dangerX);
            }

            if (State == ObserverState.Scared)
            {
                bool recovering = !danger && now >= dangerUntil && now >= coverUntil;
                bool recovered = presentation?.ShowScared(motor.Facing, recovering) ?? recovering;
                if (!recovered)
                    return;
                rejectedRoute = false;
                nextRouteProbe = now;
            }

            if (combat.HasAvailablePlayer && now < observeUntil)
            {
                State = ObserverState.Observe;
                motor.Face(playerX);
            }
            else
                FollowPlayer(playerX, now);

            if (State != ObserverState.Jump)
                presentation?.Show(State, motor.Facing);
        }

        private bool UpdateTraversal(float now)
        {
            if (State is ObserverState.Jump or ObserverState.Fall)
            {
                if (motor.AdvanceTraversal())
                {
                    State = motor.IsRising ? ObserverState.Jump : ObserverState.Fall;
                    presentation?.ShowTraversal(State, motor.Facing, motor.AirAnimationProgress);
                }
                else
                {
                    State = ObserverState.Land;
                    landedAt = now;
                    presentation?.ShowTraversal(State, motor.Facing, 0f);
                }
                return true;
            }
            if (State != ObserverState.Land || now - landedAt >= landDuration)
                return false;

            presentation?.ShowTraversal(State, motor.Facing, (now - landedAt) / landDuration);
            return true;
        }

        private void FollowPlayer(float playerX, float now)
        {
            State = ObserverState.Idle;
            if (!combat.HasAvailablePlayer)
            {
                following = false;
                rejectedRoute = false;
                return;
            }

            float delta = playerX - motor.Position.x;
            float distance = Mathf.Abs(delta);
            float spacing = Mathf.Max(idealDistance, minimumDistance);
            following = distance > (following ? spacing + 0.015f : Mathf.Max(followThreshold, spacing));
            if (!following)
            {
                rejectedRoute = false;
                return;
            }

            float destination = playerX - Mathf.Sign(delta) * spacing;
            FollowDestination = destination;
            bool groundedPlayer = combat.TryGetGroundedPlayerFeet(out Vector2 targetFeet);
            bool differentHeight = groundedPlayer && Mathf.Abs(targetFeet.y - motor.Position.y) > 0.2f;
            if (differentHeight && TryTraverse(targetFeet, destination, now))
                return;

            float multiplier = distance >= catchUpDistance ? catchUpMultiplier : 1f;
            if (motor.TryStep(destination, multiplier))
                State = ObserverState.Follow;
            else if (groundedPlayer && !differentHeight)
                TryTraverse(targetFeet, destination, now);
        }

        private bool TryTraverse(Vector2 targetFeet, float destination, float now)
        {
            if (now < nextRouteProbe || (rejectedRoute &&
                (motor.Position - rejectedStart).sqrMagnitude < 0.04f &&
                (targetFeet - rejectedTarget).sqrMagnitude < 0.04f))
                return false;
            nextRouteProbe = now + 0.25f;
            if (!motor.TryBeginTraversal(targetFeet, destination, minimumDistance))
            {
                rejectedRoute = true;
                rejectedStart = motor.Position;
                rejectedTarget = targetFeet;
                return false;
            }

            rejectedRoute = false;
            State = ObserverState.Jump;
            presentation?.ShowTraversal(State, motor.Facing, 0f);
            return true;
        }
    }
}
