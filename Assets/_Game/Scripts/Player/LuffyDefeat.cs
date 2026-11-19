using Game.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    [DefaultExecutionOrder(120)]
    public sealed class LuffyDefeat : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float respawnProtection = 2f;

        private PrototypeRun run;
        private LuffyDefense defense;
        private Rigidbody2D body;
        private PrototypeMovementBounds bounds;
        private LuffyGameOverSequence cinematic;
        private LuffyCombat combat;
        private LuffyMotor motor;
        private LuffyAnimation animationDriver;
        private HatSpritePresentation hat;
        private ElasticKickPresentation kick;
        private SpriteRenderer visual;
        private Color normalColor;

        private void Awake()
        {
            run = GetComponent<PrototypeRun>();
            defense = GetComponent<LuffyDefense>();
            body = GetComponent<Rigidbody2D>();
            bounds = GetComponent<PrototypeMovementBounds>();
            cinematic = GetComponent<LuffyGameOverSequence>();
            combat = GetComponent<LuffyCombat>();
            motor = GetComponent<LuffyMotor>();
            animationDriver = GetComponent<LuffyAnimation>();
            hat = GetComponent<HatSpritePresentation>();
            kick = GetComponent<ElasticKickPresentation>();
            visual = transform.Find("Visual").GetComponent<SpriteRenderer>();
            normalColor = visual.color;
        }

        private void OnEnable() => defense.Defeated += OnDefeated;
        private void OnDisable() => defense.Defeated -= OnDefeated;

        private void LateUpdate()
        {
            switch (run.State.Phase)
            {
                case RunPhase.Respawning:
                case RunPhase.FinalDefeat:
                    AdvanceCinematic();
                    break;
                case RunPhase.GameOver:
                    var keyboard = Keyboard.current;
                    if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
                        run.TryRestart();
                    break;
                case RunPhase.Playing:
                    UpdateColor();
                    break;
            }
        }

        private void UpdateColor()
        {
            bool hurt = defense.IsRecentlyHit && defense.LastImpact != DefenseImpact.Blocked;
            var color = hurt ? new Color(1f, 0.55f, 0.55f, normalColor.a) : normalColor;
            if (defense.IsInvulnerable)
                color.a *= Mathf.PingPong(Time.time * 8f, 0.5f) + 0.5f;
            visual.color = color;
        }

        private void OnDefeated()
        {
            if (!run.State.LoseLife())
                return;

            SetControlEnabled(false);
            bounds.AllowPitRespawn = false;
            body.linearVelocityX = 0f;
            visual.color = new Color(0.75f, 0.60f, 0.60f, normalColor.a);
            cinematic.Begin(run.State.Phase == RunPhase.FinalDefeat);
        }

        private void AdvanceCinematic()
        {
            var previous = cinematic.Stage;
            cinematic.Tick(Time.deltaTime);
            if (cinematic.Stage == previous)
                return;

            if (cinematic.Stage == DeathStage.RespawnSupport)
            {
                defense.RestoreForReveal();
                visual.color = normalColor;
                bounds.RespawnAtStart();
            }
            else if (cinematic.Stage == DeathStage.Complete)
            {
                if (run.State.Phase == RunPhase.FinalDefeat)
                    run.State.FinishFinalDefeat();
                else
                    FinishRespawn();
            }
        }

        private void FinishRespawn()
        {
            defense.BeginRespawnProtection(respawnProtection);
            bounds.AllowPitRespawn = true;
            SetControlEnabled(true);
            animationDriver.ResetPresentationAfterRespawn();
            run.State.FinishRespawn();
        }

        private void SetControlEnabled(bool active)
        {
            combat.enabled = active;
            motor.enabled = active;
            animationDriver.enabled = active;
            hat.enabled = active;
            kick.enabled = active;
        }
    }
}
