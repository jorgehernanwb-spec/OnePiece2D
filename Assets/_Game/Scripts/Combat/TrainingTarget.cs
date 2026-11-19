using UnityEngine;

namespace Game.Combat
{
    public sealed class TrainingTarget : DamageReceiver
    {
        [SerializeField] private SpriteRenderer visual;
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        private Color restColor;
        private Vector3 spawn;
        private Vector3 destination;
        private float reactionEnds;
        private bool reacting;

        public override CombatTeam Team => CombatTeam.Pirate;
        public int HitCount { get; private set; }
        public float Health { get; private set; }
        public AttackHit LastHit { get; private set; }

        private void Awake()
        {
            spawn = transform.position;
            destination = spawn;
            restColor = visual.color;
            Health = maxHealth;
        }

        public override void ReceiveHit(AttackHit hit)
        {
            HitCount++;
            Health = Mathf.Max(0f, Health - hit.Damage);
            LastHit = hit;
            destination.x = Mathf.Clamp(destination.x + hit.Push.x, spawn.x - 2.5f, spawn.x + 2.5f);
            reactionEnds = Time.time + hit.ReactionDuration;
            reacting = true;

            visual.color = hit.Reaction switch
            {
                HitReaction.Knockback => new Color(1f, 0.43f, 0.18f),
                HitReaction.Knockdown => new Color(0.9f, 0.27f, 0.36f),
                _ => new Color(1f, 0.82f, 0.31f),
            };
            float direction = hit.Push.x < 0f ? -1f : 1f;
            float angle = hit.Reaction == HitReaction.Knockdown ? 90f : 12f;
            visual.transform.localRotation = Quaternion.Euler(0f, 0f, -angle * direction);
        }

        private void Update()
        {
            transform.position = Vector3.MoveTowards(transform.position, destination, 9f * Time.deltaTime);
            if (!reacting || Time.time < reactionEnds)
                return;

            reacting = false;
            visual.color = restColor;
            visual.transform.localRotation = Quaternion.identity;
            if (Health <= 0f)
            {
                Health = maxHealth;
                destination = spawn;
            }
        }
    }
}
