using Game.Combat;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Enemies
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AlvidaBoss), typeof(Animator), typeof(SpriteRenderer))]
    public sealed class AlvidaLevelEnding : MonoBehaviour
    {
        private static readonly int DefeatState = Animator.StringToHash("Defeat");
        private const float DialogueSeconds = 3.2f;

        [SerializeField] private PrototypeRun run;
        [SerializeField] private Camera arenaCamera;

        private AlvidaBoss boss;
        private Animator animator;
        private SpriteRenderer bossSprite;
        private LuffyBazooka bazooka;
        private StoryPanel panel;
        private bool victoryReceived;
        private double dialogueEnds;

        public bool IsDialogueVisible { get; private set; }
        public bool IsComplete { get; private set; }

        private void Awake()
        {
            boss = GetComponent<AlvidaBoss>();
            animator = GetComponent<Animator>();
            bossSprite = GetComponent<SpriteRenderer>();
            bazooka = run.GetComponent<LuffyBazooka>();
            panel = new StoryPanel(transform);
        }

        private void OnEnable() => boss.Defeated += BeginVictory;
        private void OnDisable() => boss.Defeated -= BeginVictory;

        private void BeginVictory()
        {
            if (victoryReceived)
                return;

            victoryReceived = true;
            run.GetComponent<LuffyAttackInput>().enabled = false;
        }

        private void LateUpdate()
        {
            if (!victoryReceived)
                return;

            if (run.State.Phase == RunPhase.Playing && bazooka.Phase == BazookaPhase.Idle && run.State.CompleteLevel())
            {
                run.GetComponent<LuffyMotor>().enabled = false;
                run.GetComponent<LuffyCombat>().enabled = false;
                run.GetComponent<LuffyDefense>().enabled = false;
                run.GetComponent<Rigidbody2D>().linearVelocityX = 0f;
            }

            if (IsComplete)
            {
                var keyboard = Keyboard.current;
                if (keyboard != null && keyboard.enterKey.wasPressedThisFrame)
                    run.TryRestartCompletedLevel();
            }
            else if (IsDialogueVisible)
            {
                if (Time.timeAsDouble >= dialogueEnds)
                {
                    IsDialogueVisible = false;
                    IsComplete = true;
                    panel.Show("FIN DEL NIVEL — EL BARCO DE ALVIDA", "Pulsa Enter para volver a empezar");
                }
            }
            else if (run.State.Phase == RunPhase.LevelComplete && DefeatAnimationFinished())
            {
                IsDialogueVisible = true;
                dialogueEnds = Time.timeAsDouble + DialogueSeconds;
                panel.Show("Luffy", "¡Voy a ser el Rey de los Piratas!");
            }

            if (IsDialogueVisible || IsComplete)
                panel.Place(arenaCamera);
        }

        private bool DefeatAnimationFinished()
        {
            var state = animator.GetCurrentAnimatorStateInfo(0);
            return state.shortNameHash == DefeatState && state.normalizedTime >= 1f
                && bossSprite.sprite != null && bossSprite.sprite.name == "Defeat_08";
        }
    }
}
