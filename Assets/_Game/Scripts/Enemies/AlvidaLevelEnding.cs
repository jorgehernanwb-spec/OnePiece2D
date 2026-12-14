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
        [SerializeField] private SpriteRenderer cobyVisual;
        [SerializeField] private BoxCollider2D victoryDeck;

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

            if (run.State.Phase == RunPhase.LevelComplete && HasFinalPose())
                SeparateVictorySprites();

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
            return state.shortNameHash == DefeatState && state.normalizedTime >= 1f && HasFinalPose();
        }

        private bool HasFinalPose() => bossSprite.sprite != null && bossSprite.sprite.name == "Defeat_08";

        private void SeparateVictorySprites()
        {
            if (cobyVisual == null || victoryDeck == null)
                return;

            Bounds coby = cobyVisual.bounds;
            Bounds alvida = bossSprite.bounds;
            if (!coby.Intersects(alvida))
                return;

            const float clearance = 0.10f;
            Bounds deck = victoryDeck.bounds;
            float left = alvida.min.x - coby.max.x - clearance;
            float right = alvida.max.x - coby.min.x + clearance;
            bool fitsLeft = coby.min.x + left >= deck.min.x + clearance;
            bool fitsRight = coby.max.x + right <= deck.max.x - clearance;
            if (fitsLeft || fitsRight)
            {
                float offset = fitsLeft && (!fitsRight || -left <= right) ? left : right;
                cobyVisual.transform.position += Vector3.right * offset;
            }
        }
    }
}
