using Game.Audio;
using Game.Enemies;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Game
{
    [DefaultExecutionOrder(-200)]
    [DisallowMultipleComponent]
    public sealed class ShipMenus : MonoBehaviour
    {
        public const string MainScene = "ShipMainMenu";
        private const string FirstDeck = "PrototypeMovement";
        private enum Page { Home, Controls, Audio }

        private static ShipMenus activePause;
        internal static bool IsPaused => activePause != null;

        [SerializeField] private Texture2D deckArt;
        private PrototypeRun run;
        private AlvidaBoss boss;
        private Page page;
        private float previousTimeScale;
        private int selection;
        private bool loading;
        private GUIStyle heading;
        private GUIStyle subtitle;
        private GUIStyle label;
        private GUIStyle button;
        private GUIStyle selectedButton;

        private static readonly string[] MainOptions = { "JUGAR", "CONTROLES", "CONFIGURACIÓN", "SALIR" };
        private static readonly string[] PauseOptions =
            { "CONTINUAR", "CONTROLES", "CONFIGURACIÓN", "REINICIAR PARTIDA", "VOLVER AL MENÚ PRINCIPAL" };
        private static readonly string[] ControlRows =
        {
            "A / D · ← / →    Moverse",
            "Espacio    Saltar",
            "S / ↓ / C    Agacharse",
            "J / clic izquierdo / Enter    Puñetazo",
            "K    Patada     ·     Shift izquierdo o derecho    Guardia",
            "L    Pistol     ·     I    Gatling     ·     U    Bazooka",
            "E    Cambiar de cubierta     ·     F    Avanzar diálogo",
            "Escape    Pausa     ·     R    Reiniciar tras Game Over",
            "Enter    Nueva partida tras la victoria",
            "Mando   Stick izq. mover · Sur saltar · Este agacharse · Oeste golpear",
            "Entrenamiento   F6 puño · F7 espada · F8 disparo"
        };

        private bool IsMain => gameObject.scene.name == MainScene;
        private bool CanPause => run != null && !run.IsLoading && run.State.Phase == RunPhase.Playing
            && (boss == null || boss.State != AlvidaBossState.Defeated);
        private bool Visible => IsMain || activePause == this;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Bootstrap()
        {
            activePause = null;
            SceneManager.sceneLoaded -= AttachToRun;
            SceneManager.sceneLoaded += AttachToRun;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AttachToStartupRun() => AttachToRun(SceneManager.GetActiveScene(), LoadSceneMode.Single);

        private static void AttachToRun(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single || !(ShipAudio.IsDeckScene(scene.name) || scene.name == "AlvidaArena"))
                return;

            var current = FindAnyObjectByType<PrototypeRun>();
            if (current == null || current.gameObject.scene != scene || current.TryGetComponent<ShipMenus>(out _))
                return;

            var menu = current.gameObject.AddComponent<ShipMenus>();
            menu.run = current;
            menu.boss = FindAnyObjectByType<AlvidaBoss>();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (loading || keyboard == null)
                return;

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (Visible && page != Page.Home)
                    Show(Page.Home);
                else if (activePause == this)
                    Resume();
                else if (!IsMain && CanPause)
                {
                    activePause = this;
                    previousTimeScale = Time.timeScale;
                    Time.timeScale = 0f;
                    ShipAudio.Instance?.SetPaused(true);
                    Show(Page.Home);
                }
                return;
            }

            if (!Visible)
                return;

            int count = page == Page.Home ? (IsMain ? MainOptions.Length : PauseOptions.Length)
                : page == Page.Audio ? 6 : 1;
            if (keyboard.upArrowKey.wasPressedThisFrame)
                selection = (selection + count - 1) % count;
            if (keyboard.downArrowKey.wasPressedThisFrame)
                selection = (selection + 1) % count;
            if (page == Page.Audio && selection < 3)
            {
                float direction = keyboard.rightArrowKey.wasPressedThisFrame ? 0.05f
                    : keyboard.leftArrowKey.wasPressedThisFrame ? -0.05f : 0f;
                if (direction != 0f && ShipAudio.Instance is ShipAudio audio)
                    Adjust(audio, selection, direction);
            }
            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                Activate(selection);
        }

        private void OnDisable()
        {
            if (activePause == this)
                Resume();
        }

        private void Resume()
        {
            activePause = null;
            Time.timeScale = previousTimeScale;
            ShipAudio.Instance?.SetPaused(false);
        }

        private void Show(Page destination)
        {
            page = destination;
            selection = 0;
        }

        private void Activate(int index)
        {
            if (loading)
                return;

            var audio = ShipAudio.Instance;
            audio?.PlayMenuClick();
            if (page == Page.Controls)
            {
                Show(Page.Home);
                return;
            }

            if (page == Page.Audio)
            {
                if (index == 3 && audio != null)
                    audio.SetVolumes(audio.MasterVolume, audio.MusicVolume, audio.EffectsVolume, !audio.Muted);
                if (index == 4 && audio != null)
                    audio.SetVolumes(1f, 1f, 1f, false);
                if (index == 5)
                    Show(Page.Home);
                return;
            }

            switch (index)
            {
                case 0:
                    if (IsMain)
                        Load(FirstDeck);
                    else
                        Resume();
                    break;
                case 1:
                    Show(Page.Controls);
                    break;
                case 2:
                    Show(Page.Audio);
                    break;
                case 3:
                    if (IsMain)
                        Application.Quit();
                    else
                        Load(FirstDeck);
                    break;
                case 4:
                    Load(MainScene);
                    break;
            }
        }

        private void Load(string destination)
        {
            if (!Application.CanStreamedLevelBeLoaded(destination))
                return;

            loading = SceneManager.LoadSceneAsync(destination, LoadSceneMode.Single) != null;
            // Keep the old deck frozen until scene unload calls OnDisable.
        }

        private static void Adjust(ShipAudio audio, int index, float delta)
        {
            float master = audio.MasterVolume;
            float music = audio.MusicVolume;
            float effects = audio.EffectsVolume;
            audio.SetVolumes(master + (index == 0 ? delta : 0f), music + (index == 1 ? delta : 0f),
                effects + (index == 2 ? delta : 0f), audio.Muted);
        }

        private void OnGUI()
        {
            if (!Visible)
                return;

            InitStyles();
            GUI.depth = -100;
            if (IsMain && deckArt != null)
            {
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), deckArt, ScaleMode.ScaleAndCrop);
                Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.018f, 0.07f, 0.11f, 0.68f));
            }
            else
                Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.014f, 0.04f, 0.06f, 0.80f));

            float scale = Mathf.Min(Screen.width / 960f, Screen.height / 600f);
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 960f * scale) / 2f,
                (Screen.height - 600f * scale) / 2f), Quaternion.identity, new Vector3(scale, scale, 1f));

            float width = page == Page.Controls ? 744f : 520f;
            float x = (960f - width) / 2f;
            Fill(new Rect(x + 8, 42, width, 532), new Color(0f, 0f, 0f, 0.48f));
            Fill(new Rect(x, 34, width, 532), new Color(0.68f, 0.46f, 0.23f));
            Fill(new Rect(x + 3, 37, width - 6, 526), new Color(0.055f, 0.125f, 0.15f));
            Fill(new Rect(x + 23, 155, width - 46, 2), new Color(0.68f, 0.46f, 0.23f));

            string title = page == Page.Controls ? "CONTROLES" : page == Page.Audio ? "CONFIGURACIÓN"
                : IsMain ? "ONE PIECE 2D" : "PAUSA";
            GUI.Label(new Rect(x, 56, width, 67), title, heading);
            GUI.Label(new Rect(x, 121, width, 29), "EL BARCO DE ALVIDA", subtitle);

            if (page == Page.Home)
            {
                var options = IsMain ? MainOptions : PauseOptions;
                for (int i = 0; i < options.Length; i++)
                    DrawButton(i, options[i], new Rect(280, 188 + i * 58, 400, 46));
            }
            else if (page == Page.Controls)
            {
                for (int i = 0; i < ControlRows.Length; i++)
                    GUI.Label(new Rect(x + 24, 170 + i * 28, width - 48, 30), ControlRows[i], label);
                DrawButton(0, "VOLVER", new Rect(280, 483, 400, 44));
            }
            else if (ShipAudio.Instance is ShipAudio audio)
            {
                DrawVolume(0, "General", audio.MasterVolume, audio);
                DrawVolume(1, "Música", audio.MusicVolume, audio);
                DrawVolume(2, "Efectos", audio.EffectsVolume, audio);
                DrawButton(3, audio.Muted ? "SILENCIO · ACTIVADO" : "SILENCIO · DESACTIVADO", new Rect(280, 355, 400, 42));
                DrawButton(4, "RESTAURAR VALORES", new Rect(280, 405, 400, 42));
                DrawButton(5, "VOLVER", new Rect(280, 455, 400, 42));
            }

            GUI.Label(new Rect(x, 532, width, 22), page == Page.Audio
                ? "↑ ↓ Seleccionar   ·   ← → Ajustar   ·   Enter Confirmar"
                : "↑ ↓ Seleccionar   ·   Enter Confirmar", subtitle);
            GUI.matrix = previous;
        }

        private void DrawVolume(int index, string caption, float value, ShipAudio audio)
        {
            float y = 186 + index * 52;
            Color accent = selection == index ? new Color(0.74f, 0.48f, 0.22f) : new Color(0.16f, 0.31f, 0.34f);
            Fill(new Rect(273, y, 414, 42), accent);
            Fill(new Rect(275, y + 2, 410, 38), new Color(0.07f, 0.17f, 0.20f));
            GUI.Label(new Rect(286, y, 105, 42), caption, label);
            GUI.Label(new Rect(620, y, 65, 42), $"{value:P0}", label);
            float changed = GUI.HorizontalSlider(new Rect(392, y + 12, 213, 21), value, 0f, 1f);
            if (changed != value)
            {
                selection = index;
                Adjust(audio, index, changed - value);
            }
        }

        private void DrawButton(int index, string caption, Rect rect)
        {
            bool hovered = rect.Contains(Event.current.mousePosition);
            bool highlighted = hovered || selection == index;
            Fill(rect, highlighted ? new Color(0.93f, 0.65f, 0.30f) : new Color(0.23f, 0.40f, 0.43f));
            Fill(new Rect(rect.x + 3, rect.y + 3, rect.width - 6, rect.height - 6),
                highlighted ? new Color(0.43f, 0.24f, 0.13f) : new Color(0.10f, 0.24f, 0.28f));
            if (GUI.Button(rect, caption, highlighted ? selectedButton : button))
                Activate(index);
        }

        private void InitStyles()
        {
            if (heading != null)
                return;

            heading = Style(54, new Color(1f, 0.81f, 0.45f), FontStyle.Bold);
            subtitle = Style(16, new Color(0.89f, 0.71f, 0.48f), FontStyle.Bold);
            label = Style(19, new Color(0.96f, 0.92f, 0.80f));
            label.alignment = TextAnchor.MiddleLeft;
            button = Style(22, new Color(0.98f, 0.93f, 0.79f), FontStyle.Bold);
            selectedButton = Style(22, new Color(1f, 0.82f, 0.43f), FontStyle.Bold);
        }

        private static GUIStyle Style(int size, Color color, FontStyle font = FontStyle.Normal)
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = size,
                fontStyle = font
            };
            style.normal.textColor = style.hover.textColor = style.active.textColor = color;
            return style;
        }

        private static void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
