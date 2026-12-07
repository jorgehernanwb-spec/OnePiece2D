using Game.Combat;
using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(AlvidaCombat))]
    public sealed class AlvidaCombatPreview : MonoBehaviour
    {
        [SerializeField] private Camera previewCamera;
        private AlvidaCombat combat;
        private AlvidaBoss boss;
        private Rigidbody2D body;
        private Vector2 spawn;

        private void Awake()
        {
            combat = GetComponent<AlvidaCombat>();
            boss = GetComponent<AlvidaBoss>();
            body = GetComponent<Rigidbody2D>();
            spawn = body.position;
        }

        public void RestartEncounter()
        {
            body.position = spawn;
            body.linearVelocity = Vector2.zero;
            if (combat.Target != null)
            {
                combat.Target.RestoreForReveal();
                combat.Target.GetComponent<PrototypeMovementBounds>()?.RespawnAtStart();
                combat.Target.BeginRespawnProtection(0f);
            }
            boss?.ResetEncounter();
        }

        private void OnGUI()
        {
            if (previewCamera != null && Event.current.type == EventType.Repaint
                && combat.Phase != AlvidaAttackPhase.Idle)
                DrawAttackArea();

            GUILayout.BeginArea(new Rect(12f, 12f, 320f, 215f), GUI.skin.box);
            LuffyDefense target = combat.Target;
            if (boss != null)
                DrawBossStatus();
            if (target != null)
                GUILayout.Label($"Luffy   HP {target.Health:0.#}   Guardia {target.Stamina:0.#}");
            GUILayout.Label(combat.Phase == AlvidaAttackPhase.Idle
                ? "Alvida en espera"
                : $"{combat.CurrentAttack} · {combat.Phase}");
            combat.Automatic = GUILayout.Toggle(combat.Automatic, "Ataques automáticos");
            GUILayout.BeginHorizontal();
            bool wasEnabled = GUI.enabled;
            GUI.enabled = wasEnabled && combat.Phase == AlvidaAttackPhase.Idle
                && target != null && target.CanReceiveDamage
                && (boss == null || boss.State is AlvidaBossState.Phase1 or AlvidaBossState.Phase2);
            if (GUILayout.Button("Sweep"))
                combat.TryStartAttack(AlvidaAttack.Sweep);
            if (GUILayout.Button("Smash"))
                combat.TryStartAttack(AlvidaAttack.Smash);
            if (GUILayout.Button("Impact"))
                combat.TryStartAttack(AlvidaAttack.Impact);
            GUI.enabled = wasEnabled;
            GUILayout.EndHorizontal();
            if (boss != null)
            {
                GUILayout.BeginHorizontal();
                GUI.enabled = wasEnabled && boss.State < AlvidaBossState.Vulnerable;
                if (GUILayout.Button("Daño de prueba (100 HP)"))
                    boss.ReceiveHit(new AttackHit(100f, Vector2.zero, HitReaction.Stagger, 0f));
                GUI.enabled = wasEnabled;
                if (GUILayout.Button("Reiniciar"))
                    RestartEncounter();
                GUILayout.EndHorizontal();
            }
            GUILayout.EndArea();
        }

        private void DrawBossStatus()
        {
            string state = boss.State switch
            {
                AlvidaBossState.Phase1 => "Fase 1",
                AlvidaBossState.Phase2Transition => "Transición a fase 2",
                AlvidaBossState.Phase2 => "Fase 2",
                AlvidaBossState.Vulnerable => "Vulnerable · espera Bazooka",
                _ => "Derrotada"
            };
            GUILayout.Label($"Alvida   {boss.Health:0.##} / {boss.MaximumHealth:0.##} HP   {state}");
            Rect bar = GUILayoutUtility.GetRect(1f, 9f, GUILayout.ExpandWidth(true));
            Color previous = GUI.color;
            GUI.color = new Color(0.26f, 0.22f, 0.22f);
            GUI.DrawTexture(bar, Texture2D.whiteTexture);
            GUI.color = new Color(0.92f, 0.34f, 0.25f);
            bar.width *= Mathf.Clamp01(boss.Health / boss.MaximumHealth);
            GUI.DrawTexture(bar, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private void DrawAttackArea()
        {
            Rect area = combat.AttackArea;
            Vector3 min = previewCamera.WorldToScreenPoint(area.min);
            Vector3 max = previewCamera.WorldToScreenPoint(area.max);
            Rect screen = Rect.MinMaxRect(min.x, Screen.height - max.y, max.x, Screen.height - min.y);
            Color previous = GUI.color;
            Color color = combat.Phase switch
            {
                AlvidaAttackPhase.Anticipation => new Color(1f, 0.76f, 0.18f),
                AlvidaAttackPhase.Active => new Color(1f, 0.23f, 0.20f),
                _ => new Color(0.44f, 0.74f, 1f)
            };
            GUI.color = new Color(color.r, color.g, color.b, 0.24f);
            GUI.DrawTexture(screen, Texture2D.whiteTexture);
            GUI.color = color;
            GUI.DrawTexture(new Rect(screen.xMin, screen.yMin, screen.width, 2f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(screen.xMin, screen.yMax - 2f, screen.width, 2f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(screen.xMin, screen.yMin, 2f, screen.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(screen.xMax - 2f, screen.yMin, 2f, screen.height), Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
