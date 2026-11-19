using UnityEngine;

namespace Game.Combat
{
    public sealed class TrainingPirate : DamageReceiver
    {
        [SerializeField] private SpriteRenderer visual;
        private Color restColor;
        private float flashUntil;

        public override CombatTeam Team => CombatTeam.Pirate;
        public int HitCount { get; private set; }
        public float DamageReceived { get; private set; }

        private void Awake() => restColor = visual.color;

        public override void ReceiveHit(AttackHit hit)
        {
            HitCount++;
            DamageReceived += hit.Damage;
            visual.color = Color.red;
            flashUntil = Time.time + 0.4f;
        }

        private void Update()
        {
            if (Time.time >= flashUntil)
                visual.color = restColor;
        }
    }
}
