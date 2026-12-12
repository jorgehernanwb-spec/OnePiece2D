using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Combat
{
    public sealed class DefenseTraining : MonoBehaviour
    {
        [SerializeField] private LuffyDefense player;
        [SerializeField] private DamageReceiver shooter;
        [SerializeField] private Sprite bulletSprite;
        [SerializeField] private LayerMask terrain = ~0;
        [SerializeField, Min(0.1f)] private float projectileSpeed = 12f;
        [SerializeField, Min(0.1f)] private float projectileRange = 14f;
        [SerializeField, Min(0.1f)] private float reflectionRange = 10f;
        [SerializeField, Min(0f)] private float damage = 15f;

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (ShipMenus.IsPaused || keyboard == null || !player.IsAvailableForCombat)
                return;
            if (keyboard.f6Key.wasPressedThisFrame)
                player.ReceiveMelee(damage, MeleeKind.Punch, shooter.transform.position);
            if (keyboard.f7Key.wasPressedThisFrame)
                player.ReceiveMelee(damage, MeleeKind.Sword, shooter.transform.position);
            if (keyboard.f8Key.wasPressedThisFrame)
            {
                Vector2 origin = shooter.ProjectileAimPoint;
                Vector2 heading = player.ProjectileAimPoint - origin;
                SpawnBullet(origin, heading);
            }
        }

        public CombatProjectile SpawnBullet(Vector2 origin, Vector2 heading) =>
            CombatProjectile.Spawn("Training Bullet", shooter, origin, heading, projectileSpeed,
                projectileRange, damage, reflectionRange, terrain, bulletSprite);
    }
}
