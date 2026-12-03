using UnityEngine;

namespace Game.Npc
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class ObserverPresentation : MonoBehaviour
    {
        [SerializeField] private Sprite[] idle = new Sprite[6];
        [SerializeField] private Sprite[] walk = new Sprite[8];
        [SerializeField] private Sprite[] look = new Sprite[4];
        [SerializeField] private Sprite[] scaredCover = new Sprite[6];
        [SerializeField] private Sprite[] jump = new Sprite[4];
        [SerializeField] private Sprite[] fall = new Sprite[4];
        [SerializeField] private Sprite[] land = new Sprite[4];
        [SerializeField, Min(1f)] private float framesPerSecond = 8f;
        private SpriteRenderer visual;
        private ObserverState previous;
        private float startedAt;
        private float scareFrame;

        private void Awake() => visual = GetComponent<SpriteRenderer>();

        internal void Show(ObserverState state, int facing)
        {
            if (previous != state)
            {
                previous = state;
                startedAt = Time.fixedTime;
            }
            Sprite[] frames = state switch
            {
                ObserverState.Follow => walk,
                ObserverState.Observe => look,
                _ => idle
            };
            if (frames.Length > 0)
            {
                int index = Mathf.FloorToInt((Time.fixedTime - startedAt) * framesPerSecond) % frames.Length;
                visual.sprite = frames[index];
            }
            visual.flipX = facing < 0;
        }

        internal bool ShowScared(int facing, bool recovering)
        {
            if (previous != ObserverState.Scared)
            {
                previous = ObserverState.Scared;
                scareFrame = 0f;
            }
            else
            {
                float target = recovering ? 0f : Mathf.Max(0, scaredCover.Length - 1);
                scareFrame = Mathf.MoveTowards(scareFrame, target, framesPerSecond * Time.fixedDeltaTime);
            }

            if (scaredCover.Length > 0)
                visual.sprite = scaredCover[Mathf.FloorToInt(scareFrame)];
            visual.flipX = facing < 0;
            return recovering && scareFrame <= 0f;
        }

        internal void ShowTraversal(ObserverState state, int facing, float progress)
        {
            previous = state;
            Sprite[] frames = state switch
            {
                ObserverState.Jump => jump,
                ObserverState.Fall => fall,
                _ => land
            };
            if (frames.Length > 0)
                visual.sprite = frames[Mathf.Clamp((int)(progress * frames.Length), 0, frames.Length - 1)];
            visual.flipX = facing < 0;
        }
    }
}
