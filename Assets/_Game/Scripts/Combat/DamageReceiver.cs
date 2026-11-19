using UnityEngine;

namespace Game.Combat
{
    public enum CombatTeam { Player, Pirate }

    public abstract class DamageReceiver : MonoBehaviour
    {
        public abstract CombatTeam Team { get; }
        public virtual bool CanReceiveDamage => isActiveAndEnabled;
        public virtual Vector2 ProjectileAimPoint => transform.position;
        public abstract void ReceiveHit(AttackHit hit);
    }
}
