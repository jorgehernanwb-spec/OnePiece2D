using System;
using UnityEngine;

namespace Game.Combat
{
    public enum AttackKind { PunchA, PunchB, Kick, Sweep, AirKick, CrouchPunch, CrouchKick }
    public enum HitDelivery { Standard, Sword, ElasticAirKick, PiratePunch, Bazooka, Pistol, Gatling }
    public enum HitReaction { Stagger, Knockback, Knockdown }

    public readonly struct AttackHit
    {
        public AttackHit(float damage, Vector2 push, HitReaction reaction, float reactionDuration,
            HitDelivery delivery = HitDelivery.Standard, Vector2 sourcePosition = default)
        {
            Damage = damage;
            Push = push;
            Reaction = reaction;
            ReactionDuration = reactionDuration;
            Delivery = delivery;
            SourcePosition = sourcePosition;
        }

        public HitDelivery Delivery { get; }
        public Vector2 SourcePosition { get; }
        public float Damage { get; }
        public Vector2 Push { get; }
        public HitReaction Reaction { get; }
        public float ReactionDuration { get; }
    }

    [Serializable]
    public sealed class AttackDefinition
    {
        [Min(0.02f)] public float duration;
        [Range(0f, 1f)] public float impactStart;
        [Range(0f, 1f)] public float impactEnd;
        public Vector2 offset;
        public Vector2 size;
        [Min(0f)] public float damage;
        public Vector2 push;
        public HitReaction reaction;
        [Min(0f)] public float reactionDuration;

        public AttackDefinition(float duration, float start, float end, Vector2 offset, Vector2 size,
            float damage, Vector2 push, HitReaction reaction, float reactionDuration)
        {
            this.duration = duration;
            impactStart = start;
            impactEnd = end;
            this.offset = offset;
            this.size = size;
            this.damage = damage;
            this.push = push;
            this.reaction = reaction;
            this.reactionDuration = reactionDuration;
        }

        public bool IsImpact(float progress) => progress >= impactStart && progress < impactEnd;

        public AttackHit CreateHit(int facing, HitDelivery delivery, Vector2 sourcePosition, float? damageOverride = null) =>
            new(damageOverride ?? damage, new Vector2(push.x * facing, push.y), reaction, reactionDuration, delivery, sourcePosition);
    }
}
