using System;
using System.Collections.Generic;
using Game.Combat;
using UnityEngine;

using Game.Audio;

namespace Game.Enemies
{
    public enum AlvidaAttack { Sweep, Smash, Impact }
    public enum AlvidaAttackPhase { Idle, Anticipation, Active, Recovery }

    [Serializable]
    public struct AlvidaAttackProfile
    {
        [Min(0.01f)] public float anticipation;
        [Min(0.01f)] public float active;
        [Min(0.01f)] public float recovery;
        public Vector2 offset;
        public Vector2 size;
        [Min(0.01f)] public float damage;
        public MeleeKind guardKind;

        public AlvidaAttackProfile(float anticipation, float active, float recovery,
            Vector2 offset, Vector2 size, float damage, MeleeKind guardKind)
        {
            this.anticipation = anticipation;
            this.active = active;
            this.recovery = recovery;
            this.offset = offset;
            this.size = size;
            this.damage = damage;
            this.guardKind = guardKind;
        }

        public bool IsValid => anticipation > 0f && active > 0f && recovery > 0f
            && size.x > 0f && size.y > 0f && damage > 0f;

        public Rect Area(Vector2 origin, int facing)
        {
            Vector2 center = origin + new Vector2(offset.x * facing, offset.y);
            return new Rect(center - size * 0.5f, size);
        }
    }

    [DefaultExecutionOrder(10)]
    [RequireComponent(typeof(AlvidaMotor))]
    public sealed class AlvidaCombat : MonoBehaviour
    {
        [SerializeField] private LuffyDefense target;
        [SerializeField] private bool automatic = true;
        [SerializeField] private AlvidaAttackProfile sweep = new(0.36f, 0.16f, 0.32f,
            new Vector2(1.23f, 0.87f), new Vector2(2.16f, 0.68f), 16f, MeleeKind.Punch);
        [SerializeField] private AlvidaAttackProfile smash = new(0.70f, 0.12f, 0.58f,
            new Vector2(1.58f, 1.12f), new Vector2(0.90f, 2.18f), 30f, MeleeKind.Sword);
        [SerializeField] private AlvidaAttackProfile impact = new(0.55f, 0.18f, 0.70f,
            new Vector2(0.57f, 0.20f), new Vector2(2.60f, 0.44f), 24f, MeleeKind.Sword);

        private readonly List<Collider2D> overlaps = new();
        private AlvidaMotor motor;
        private Rigidbody2D body;
        private SpriteRenderer sprite;
        private AlvidaBoss boss;
        private LuffyDefense attackTarget;
        private AlvidaAttackProfile profile;
        private AlvidaAttack nextAttack;
        private int facing;
        private double phaseEnd;
        private bool hitDelivered;
        private bool encounterPaused;

        public LuffyDefense Target => target;
        public bool Automatic { get => automatic; set => automatic = value; }
        public AlvidaAttack CurrentAttack { get; private set; }
        public AlvidaAttackPhase Phase { get; private set; }
        public Rect AttackArea => Phase == AlvidaAttackPhase.Idle ? default : profile.Area(body.position, facing);

        internal float PhaseProgress
        {
            get
            {
                float duration = Phase switch
                {
                    AlvidaAttackPhase.Anticipation => profile.anticipation,
                    AlvidaAttackPhase.Active => profile.active,
                    AlvidaAttackPhase.Recovery => profile.recovery,
                    _ => 0f
                };
                return duration > 0f ? Mathf.Clamp01(1f - (float)(phaseEnd - Time.timeAsDouble) / duration) : 0f;
            }
        }

        public AlvidaAttackProfile Profile(AlvidaAttack attack) => attack switch
        {
            AlvidaAttack.Sweep => sweep,
            AlvidaAttack.Smash => smash,
            AlvidaAttack.Impact => impact,
            _ => default
        };

        private void Awake()
        {
            motor = GetComponent<AlvidaMotor>();
            body = GetComponent<Rigidbody2D>();
            sprite = GetComponent<SpriteRenderer>();
            boss = GetComponent<AlvidaBoss>();
        }

        public bool TryStartAttack(AlvidaAttack attack)
        {
            if (!CanStart())
                return false;

            AlvidaAttackProfile selected = Profile(attack);
            if (!selected.IsValid)
                return false;

            profile = selected;
            if (boss != null)
                profile.recovery = boss.RecoveryDuration(attack, profile.recovery);
            attackTarget = target;
            facing = FacingTarget();
            sprite.flipX = facing < 0;
            CurrentAttack = attack;
            hitDelivered = false;
            motor.SetAttackLock(true);
            Enter(AlvidaAttackPhase.Anticipation, Time.timeAsDouble, profile.anticipation);
            return true;
        }

        private bool CanStart() => isActiveAndEnabled && !encounterPaused && Phase == AlvidaAttackPhase.Idle
            && motor.isActiveAndEnabled && motor.Supported && target != null && target.CanReceiveDamage;

        private int FacingTarget()
        {
            float delta = target.GetComponent<Rigidbody2D>().position.x - body.position.x;
            return Mathf.Approximately(delta, 0f) ? (sprite.flipX ? -1 : 1) : (delta < 0f ? -1 : 1);
        }

        private void FixedUpdate()
        {
            if (Phase == AlvidaAttackPhase.Idle)
            {
                if (automatic && body.linearVelocityX == 0f && CanStart())
                    TryAutomaticAttack();
                return;
            }

            if (!motor.isActiveAndEnabled || !motor.Supported || attackTarget == null
                || (!hitDelivered && !attackTarget.IsAvailableForCombat))
            {
                Finish();
                return;
            }

            double now = Time.fixedTimeAsDouble;
            if (now + 0.000001 >= phaseEnd)
            {
                switch (Phase)
                {
                    case AlvidaAttackPhase.Anticipation:
                        Enter(AlvidaAttackPhase.Active, now, profile.active);
                        break;
                    case AlvidaAttackPhase.Active:
                        Enter(AlvidaAttackPhase.Recovery, now, profile.recovery);
                        break;
                    case AlvidaAttackPhase.Recovery:
                        Finish();
                        break;
                }
            }

            if (Phase == AlvidaAttackPhase.Active && !hitDelivered && attackTarget.CanReceiveDamage
                && OverlapsTarget(AttackArea, attackTarget))
            {
                hitDelivered = true;
                attackTarget.ReceiveMelee(profile.damage, profile.guardKind, body.position);
            }
        }

        private void TryAutomaticAttack()
        {
            // Rotate eligible attacks without requiring an encounter director.
            int direction = FacingTarget();
            for (int index = 0; index < 3; index++)
            {
                var attack = (AlvidaAttack)(((int)nextAttack + index) % 3);
                AlvidaAttackProfile candidate = Profile(attack);
                if (candidate.IsValid && OverlapsTarget(candidate.Area(body.position, direction), target)
                    && TryStartAttack(attack))
                {
                    nextAttack = (AlvidaAttack)(((int)attack + 1) % 3);
                    return;
                }
            }
        }

        private bool OverlapsTarget(Rect area, LuffyDefense defender)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            Physics2D.OverlapBox(area.center, area.size, 0f, filter, overlaps);
            foreach (Collider2D overlap in overlaps)
                if (overlap.GetComponentInParent<LuffyDefense>() == defender)
                    return true;
            return false;
        }

        private void Enter(AlvidaAttackPhase phase, double now, float duration)
        {
            Phase = phase;
            phaseEnd = now + duration;
            if (phase == AlvidaAttackPhase.Active)
                ShipAudio.Play(CurrentAttack switch
                {
                    AlvidaAttack.Sweep => ShipCue.Sweep,
                    AlvidaAttack.Smash => ShipCue.Smash,
                    _ => ShipCue.GroundImpact
                }, this);
        }

        internal void SetEncounterPaused(bool paused)
        {
            encounterPaused = paused;
            Finish();
        }

        internal void ResetSequence()
        {
            nextAttack = CurrentAttack = AlvidaAttack.Sweep;
            SetEncounterPaused(false);
        }

        private void Finish()
        {
            Phase = AlvidaAttackPhase.Idle;
            attackTarget = null;
            motor.SetAttackLock(encounterPaused);
        }

        private void OnDisable() => Finish();
    }
}
