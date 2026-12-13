using System;
using Game.Enemies;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PrototypeRun))]
    public sealed class DeckStory : MonoBehaviour
    {
        [Serializable]
        private struct Beat
        {
            public string id;
            public float minimumX;
            public bool approachFromRight;
            public string requiredWave;
            public Line[] lines;
        }

        [Serializable]
        private struct Line
        {
            public string speaker;
            public string text;
        }

        private const float SecondsPerLine = 3.2f;
        [SerializeField] private Beat[] beats;
        [SerializeField] private AlvidaBoss arenaBoss;

        private PrototypeRun run;
        private Camera storyCamera;
        private StoryPanel panel;
        private InputAction advance;
        private bool advanceRequested;
        private int active = -1;
        private double advanceAt;

        public string ActiveId => active < 0 ? null : beats[active].id;
        public int LineIndex { get; private set; }

        private void Awake()
        {
            run = GetComponent<PrototypeRun>();
            panel = new StoryPanel(transform);
            advance = new InputAction("Advance dialogue", InputActionType.Button, "<Keyboard>/f");
        }

        private void OnEnable()
        {
            advance.performed += RequestAdvance;
            advance.Enable();
        }

        private void OnDisable()
        {
            advance.performed -= RequestAdvance;
            advance.Disable();
            advanceRequested = false;
            panel.Hide();
        }

        private void OnDestroy() => advance.Dispose();

        private void RequestAdvance(InputAction.CallbackContext _) => advanceRequested = true;

        private void LateUpdate()
        {
            bool pressed = advanceRequested;
            advanceRequested = false;
            if (ShipMenus.IsPaused)
                return;
            if (run.IsLoading || run.State.Phase != RunPhase.Playing
                || (arenaBoss != null && arenaBoss.State == AlvidaBossState.Defeated))
            {
                panel.Hide();
                advanceAt = 0;
                return;
            }

            if (active < 0)
            {
                for (int index = 0; index < beats.Length; index++)
                {
                    var beat = beats[index];
                    bool reached = beat.approachFromRight ? transform.position.x <= beat.minimumX
                        : transform.position.x >= beat.minimumX;
                    if (!reached || run.Progress.IsConversationComplete(beat.id)
                        || (!string.IsNullOrEmpty(beat.requiredWave) && !run.Progress.IsWaveComplete(beat.requiredWave)))
                        continue;

                    active = index;
                    LineIndex = 0;
                    advanceAt = 0;
                    break;
                }
            }

            if (active < 0)
                return;

            var current = beats[active];
            if (advanceAt == 0)
                ShowLine(current);
            else if (Time.timeAsDouble >= advanceAt || pressed)
            {
                LineIndex++;
                if (LineIndex == current.lines.Length)
                {
                    run.Progress.CompleteConversation(current.id);
                    active = -1;
                    panel.Hide();
                    return;
                }

                ShowLine(current);
            }

            if (storyCamera == null)
                storyCamera = Camera.main;
            if (storyCamera != null)
                panel.Place(storyCamera, viewportY: 0.77f, viewportWidth: 0.53f);
        }

        private void ShowLine(Beat beat)
        {
            var line = beat.lines[LineIndex];
            panel.Show(line.speaker + "  ·  F: " + (LineIndex + 1 < beat.lines.Length ? "avanzar" : "cerrar"), line.text);
            advanceAt = Time.timeAsDouble + SecondsPerLine;
        }
    }
}
