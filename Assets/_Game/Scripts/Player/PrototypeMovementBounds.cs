using System;
using Game.Player;
using UnityEngine;

namespace Game
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(LuffyMotor), typeof(Rigidbody2D))]
    public sealed class PrototypeMovementBounds : MonoBehaviour
    {
        [SerializeField] private bool enforceHorizontalLimits = true;
        [SerializeField] private Vector2 horizontalLimits = new(-9.5f, 35.5f);
        [SerializeField] private float respawnBelowY = -6f;

        private Rigidbody2D body;
        private LuffyMotor motor;
        private Vector2 spawnPosition;
        private Vector2 lastSupport;
        public bool AllowPitRespawn { get; set; } = true;
        public Vector2 SpawnPosition => spawnPosition;
        public Vector2 LastSupportPosition => lastSupport;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            motor = GetComponent<LuffyMotor>();
            lastSupport = spawnPosition = body.position;
        }

        public event Action Respawned;
        public Vector2 GetHorizontalLimits() => horizontalLimits;

        private void FixedUpdate()
        {
            if (motor.enabled && motor.IsGrounded)
                lastSupport = body.position;
            if (AllowPitRespawn && body.position.y < respawnBelowY)
                RespawnAtStart();

            if (!enforceHorizontalLimits)
                return;

            var limits = GetHorizontalLimits();
            var position = body.position;
            float inside = Mathf.Clamp(position.x, limits.x, limits.y);
            if (inside != position.x)
                body.position = new Vector2(inside, position.y);

            float next = inside + body.linearVelocityX * Time.fixedDeltaTime;
            body.linearVelocityX = (Mathf.Clamp(next, limits.x, limits.y) - inside) / Time.fixedDeltaTime;
        }

        public void RespawnAtStart()
        {
            motor.ResetAfterRespawn();
            lastSupport = body.position = spawnPosition;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            Respawned?.Invoke();
        }

        private void OnValidate()
        {
            horizontalLimits.y = Mathf.Max(horizontalLimits.x, horizontalLimits.y);
        }
    }
}
