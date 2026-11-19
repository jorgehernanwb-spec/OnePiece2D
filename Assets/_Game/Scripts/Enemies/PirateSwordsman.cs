using System;
using Game.Combat;
using UnityEngine;

namespace Game.Enemies
{
    public enum SwordsmanState { Idle, Chase, Attack, Hit, Knockback, Knockdown, GetUp, Defeated, Jump }

    [RequireComponent(typeof(SwordsmanMotor), typeof(SwordsmanSword), typeof(SwordsmanPresentation))]
    public sealed class PirateSwordsman : DamageReceiver
    {
        [SerializeField, Min(1)] private float maximumHealth = 85f;
        [SerializeField, Min(0.1f)] private float detectionRange = 5f;
        [SerializeField, Min(0.1f)] private float attackRange = 1.13f;
        [SerializeField, Min(0)] private float attackHeightTolerance = 0.65f;
        [SerializeField, Min(0.02f)] private float fallDuration = 0.40f;
        [SerializeField, Min(0)] private float knockdownHold = 0.45f;
        [SerializeField, Min(0.02f)] private float getUpDuration = 0.40f;
        [SerializeField, Min(0)] private float defeatedHold = 2f;
        [SerializeField, Min(0.02f)] private float fadeDuration = 0.5f;
        [SerializeField] private float removalBelowY = -7f;
        [SerializeField] private bool elasticKickKnocksDown = true;

        [SerializeField] private string progressId;
        private PrototypeRun run;
        private SwordsmanEncounter encounter;
        private Vector2 encounterStart;
        private SwordsmanMotor motor;
        private SwordsmanSword sword;
        private SwordsmanPresentation presentation;
        private LuffyDefense target;
        private Collider2D targetCollider;
        private SwordsmanJumpPlanner jump;
        private double enteredAt;
        private double settledAt = -1;
        private float stateDuration;
        private float reactionVelocity;

        public override CombatTeam Team => CombatTeam.Pirate;
        public override bool CanReceiveDamage => base.CanReceiveDamage && State != SwordsmanState.Defeated;
        public SwordsmanState State { get; private set; }
        public float Health { get; private set; }
        public string ProgressId => progressId;
        public int Facing => motor.Facing;
        public event Action<Vector2> DefeatedOnGround;

        private void Awake()
        {
            motor = GetComponent<SwordsmanMotor>();
            sword = GetComponent<SwordsmanSword>();
            presentation = GetComponent<SwordsmanPresentation>();
            jump = GetComponent<SwordsmanJumpPlanner>();
            Health = maximumHealth;
        }

        private void Start()
        {
            encounterStart = motor.Position;
            run = FindAnyObjectByType<PrototypeRun>();
            if (string.IsNullOrEmpty(progressId))
                progressId = Guid.NewGuid().ToString("N");
            if (run != null && !run.Progress.RegisterSpawn(progressId, Health))
            {
                gameObject.SetActive(false);
                Destroy(gameObject);
                return;
            }

            target = FindAnyObjectByType<LuffyDefense>();
            if (target != null)
            {
                motor.IgnoreActor(target);
                targetCollider = target.GetComponent<Collider2D>();
            }
        }

        public void BindEncounter(SwordsmanEncounter owner) => encounter = owner;

        public void ReturnToEncounterStart()
        {
            if (!CanReceiveDamage)
                return;

            SetState(SwordsmanState.Idle);
            encounter?.Release(this);
            motor.ReturnTo(encounterStart);
        }

        private void OnDisable() => encounter?.Release(this);

        private void FixedUpdate()
        {
            double now = Time.fixedTimeAsDouble;
            float elapsed = (float)(now - enteredAt);
            if (motor.Position.y < removalBelowY)
            {
                sword.End();
                Destroy(gameObject);
                return;
            }

            switch (State)
            {
                case SwordsmanState.Defeated:
                    UpdateDefeat(now, elapsed);
                    break;
                case SwordsmanState.Jump:
                    if (jump.HasLanded)
                    {
                        motor.Stop();
                        SetState(SwordsmanState.Idle);
                    }
                    break;
                case SwordsmanState.Attack:
                    if (target == null || !target.IsAvailableForCombat)
                    {
                        SetState(SwordsmanState.Idle);
                        break;
                    }
                    motor.Stop();
                    if (elapsed < stateDuration)
                        sword.Tick(elapsed, motor, target);
                    else
                        SetState(SwordsmanState.Idle);
                    break;
                case SwordsmanState.Hit:
                case SwordsmanState.Knockback:
                    if (elapsed < stateDuration)
                        motor.React(reactionVelocity);
                    else
                        SetState(SwordsmanState.Idle);
                    break;
                case SwordsmanState.Knockdown:
                    motor.React(elapsed < fallDuration ? reactionVelocity : 0f);
                    if (elapsed >= stateDuration && motor.Supported)
                        SetState(SwordsmanState.GetUp, getUpDuration);
                    break;
                case SwordsmanState.GetUp:
                    motor.Stop();
                    if (elapsed >= stateDuration)
                        SetState(SwordsmanState.Idle);
                    break;
                default:
                    UpdateAwareness(now);
                    break;
            }
            presentation.Face(motor.Facing);
        }

        public override void ReceiveHit(AttackHit hit)
        {
            if (!CanReceiveDamage)
                return;

            Health = Mathf.Max(0f, Health - hit.Damage);
            run?.Progress.RecordHealth(progressId, Health);
            if (Health == 0f)
            {
                motor.Stop();
                SetState(SwordsmanState.Defeated, fallDuration);
                return;
            }

            // Further damage is allowed during recovery without restarting the reaction.
            if (State == SwordsmanState.Knockdown || State == SwordsmanState.GetUp)
                return;
            bool knockdown = hit.Reaction == HitReaction.Knockdown
                || (elasticKickKnocksDown && hit.Delivery == HitDelivery.ElasticAirKick);
            if (!knockdown && (State == SwordsmanState.Hit || State == SwordsmanState.Knockback))
                return;

            float duration = Mathf.Max(0.08f, hit.ReactionDuration);
            reactionVelocity = hit.Push.x / (knockdown ? fallDuration : duration);
            if (knockdown)
                SetState(SwordsmanState.Knockdown, fallDuration + knockdownHold);
            else
                SetState(hit.Reaction == HitReaction.Knockback ? SwordsmanState.Knockback : SwordsmanState.Hit, duration);
        }

        private void UpdateAwareness(double now)
        {
            if (target == null || !target.IsAvailableForCombat)
            {
                encounter?.Release(this);
                SetState(SwordsmanState.Idle);
                motor.Stop();
                return;
            }

            Vector2 delta = target.ProjectileAimPoint - motor.Position;
            if (delta.sqrMagnitude > detectionRange * detectionRange ||
                (encounter != null && !encounter.IsActiveFor(target.ProjectileAimPoint)))
            {
                encounter?.Release(this);
                SetState(SwordsmanState.Idle);
                motor.Stop();
                return;
            }

            motor.Face(delta.x);
            bool visible = motor.HasSight(target.ProjectileAimPoint);
            bool higher = delta.y > 0.45f;
            var feet = new Vector2(targetCollider.bounds.center.x, targetCollider.bounds.min.y);
            if (jump != null && higher && jump.TryLaunch(feet, requireRise: true))
            {
                SetState(SwordsmanState.Jump);
                return;
            }

            if (!visible && !higher)
            {
                encounter?.Release(this);
                motor.Stop();
                SetState(SwordsmanState.Idle);
                return;
            }
            if (visible && Mathf.Abs(delta.x) <= attackRange && Mathf.Abs(delta.y) <= attackHeightTolerance)
            {
                motor.Stop();
                bool ready = motor.Supported && sword.IsReady(now);
                if (!ready)
                    encounter?.Release(this);
                if (ready && (encounter == null || encounter.TryAttack(this, now)))
                {
                    sword.Begin(now);
                    SetState(SwordsmanState.Attack, sword.Duration);
                }
                else
                    SetState(SwordsmanState.Idle);
                return;
            }

            encounter?.Release(this);
            SetState(SwordsmanState.Chase);
            if (!motor.Chase(encounter != null ? encounter.ApproachSpeed(this, motor.Position, delta) : 1f) && visible && jump != null && jump.TryLaunch(feet, requireRise: false))
                SetState(SwordsmanState.Jump);
        }

        private void SetState(SwordsmanState next, float duration = 0f)
        {
            if (State == next)
                return;
            if (State == SwordsmanState.Attack)
                sword.End();
            if (State == SwordsmanState.Attack || next is SwordsmanState.Hit or SwordsmanState.Knockback
                or SwordsmanState.Knockdown or SwordsmanState.GetUp or SwordsmanState.Defeated or SwordsmanState.Jump)
                encounter?.Release(this);

            State = next;
            enteredAt = Time.timeAsDouble;
            stateDuration = duration;
            presentation.Play(next, next == SwordsmanState.Knockdown ? fallDuration : duration);
        }

        private void UpdateDefeat(double now, float elapsed)
        {
            motor.Stop();
            if (elapsed < fallDuration || !motor.Supported)
                return;
            if (settledAt < 0)
            {
                settledAt = now;
                DefeatedOnGround?.Invoke((Vector2)GetComponent<BoxCollider2D>().bounds.center
                    + Vector2.down * GetComponent<BoxCollider2D>().bounds.extents.y);
            }

            float fading = (float)(now - settledAt) - defeatedHold;
            if (fading < 0f)
                return;
            presentation.Fade(1f - Mathf.Clamp01(fading / fadeDuration));
            if (fading >= fadeDuration)
                Destroy(gameObject);
        }
    }
}
