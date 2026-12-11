using UnityEngine;

using Game.Audio;

namespace Game.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    [RequireComponent(typeof(LuffyInput), typeof(LuffyGroundCheck))]
    public sealed class LuffyMotor : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float walkSpeed = 4f;
        [SerializeField, Min(0f)] private float jumpSpeed = 7f;
        [SerializeField, Range(0.25f, 1f)] private float crouchedHeightRatio = 0.6f;

        private LuffyInput controls;
        private LuffyGroundCheck groundCheck;
        private Rigidbody2D body;
        private BoxCollider2D bodyCollider;
        private Vector2 standingSize;
        private Vector2 standingOffset;
        private bool awaitingRespawnContacts;
        private float punchPushSpeed;
        private double punchPushUntil;
        private float previousVerticalSpeed;

        public bool HoldCrouchForAttack { get; set; }
        internal bool SpecialActionLocked { get; set; }
        public bool CrouchRequested => controls.CrouchHeld;
        public bool IsGrounded { get; private set; }
        public bool IsCrouching { get; private set; }
        public bool IsWalking => IsGrounded && !IsCrouching && Mathf.Abs(body.linearVelocityX) > 0.01f;
        public int FacingDirection { get; private set; } = 1;

        private void Awake()
        {
            controls = GetComponent<LuffyInput>();
            groundCheck = GetComponent<LuffyGroundCheck>();
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<BoxCollider2D>();
            standingSize = bodyCollider.size;
            standingOffset = bodyCollider.offset;
        }

        private void FixedUpdate()
        {
            var velocity = body.linearVelocity;
            bool wasAirborne = !IsGrounded && !awaitingRespawnContacts;
            IsGrounded = !awaitingRespawnContacts && velocity.y <= 0.01f && groundCheck.HasSupport();
            awaitingRespawnContacts = false;
            if (wasAirborne && IsGrounded && previousVerticalSpeed < -0.1f)
                ShipAudio.Play(previousVerticalSpeed < -8.5f ? ShipCue.HardLand : ShipCue.Land, this);
            SetCrouching(IsGrounded && !SpecialActionLocked && (CrouchRequested || HoldCrouchForAttack));

            float horizontal = IsCrouching || SpecialActionLocked ? 0f : controls.Horizontal;
            velocity.x = horizontal * walkSpeed;
            if (Time.fixedTimeAsDouble < punchPushUntil)
                velocity.x += punchPushSpeed;
            if (Mathf.Abs(horizontal) > 0.01f)
                FacingDirection = horizontal < 0f ? -1 : 1;

            if (controls.ConsumeJump() && IsGrounded && !IsCrouching && !SpecialActionLocked)
            {
                velocity.y = jumpSpeed;
                IsGrounded = false;
                ShipAudio.Play(ShipCue.Jump, this);
            }

            body.linearVelocity = velocity;
            previousVerticalSpeed = velocity.y;
        }

        internal void ApplyPunchPush(float distance, float duration)
        {
            if (duration <= 0f)
                return;

            punchPushSpeed = distance / duration;
            punchPushUntil = Time.timeAsDouble + duration;
        }

        public void ResetAfterRespawn()
        {
            punchPushUntil = 0;
            controls.ConsumeJump();
            IsGrounded = false;
            awaitingRespawnContacts = true;
            previousVerticalSpeed = 0f;
            SetCrouching(false);
        }

        private void SetCrouching(bool crouching)
        {
            if (IsCrouching == crouching)
                return;

            IsCrouching = crouching;
            float height = crouching ? standingSize.y * crouchedHeightRatio : standingSize.y;
            bodyCollider.size = new Vector2(standingSize.x, height);
            bodyCollider.offset = standingOffset + Vector2.down * ((standingSize.y - height) * 0.5f);
        }
    }
}
