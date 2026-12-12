using System;
using System.Collections.Generic;
using Game.Combat;
using Game.Enemies;
using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Audio
{
    internal enum ShipCue
    {
        Step, Jump, Land, HardLand, Punch, Kick, Hit, Guard, Hurt, PistolReady, PistolStretch,
        Gatling, BazookaReady, BazookaStretch, BazookaHit, Sword, Shot, EnemyDown, Sweep, Smash,
        GroundImpact, Dialogue, ExitOpen, Exit, Pickup, Victory, GameOver
    }

    [DisallowMultipleComponent]
    public sealed class ShipAudio : MonoBehaviour
    {
        private const string ClipPath = "ShipAudio/";
        private const float MusicGain = 0.26f;
        private const float AmbienceGain = 0.22f;
        private const float EffectsGain = 0.15f;
        private const float UiGain = 0.09f;
        private static ShipAudio instance;

        private readonly Dictionary<ShipCue, AudioClip> cues = new();
        private AudioSource music;
        private AudioSource outgoingMusic;
        private AudioSource ambience;
        private AudioSource effects;
        private AudioSource ui;
        private AudioClip pendingAmbience;
        private UnityEngine.SceneManagement.Scene scene;
        private PrototypeRun run;
        private AlvidaBoss boss;
        private LuffyMotor motor;
        private LuffyInput controls;
        private RunState session;
        private float musicEnvelope;
        private float outgoingEnvelope;
        private float ambienceEnvelope;
        private float stepRemaining;
        private float victoryRemaining = -1f;
        private bool victory;
        private bool gameOver;
        private float master = 1f;
        private float musicVolume = 1f;
        private float effectsVolume = 1f;
        private bool muted;

        private const string Preference = "ShipAudio.";
        public static ShipAudio Instance => instance;
        public float MasterVolume => master;
        public float MusicVolume => musicVolume;
        public float EffectsVolume => effectsVolume;
        public bool Muted => muted;

        internal event Action<ShipCue> CuePlayed;
        internal AudioSource CurrentMusic => music;
        internal AudioClip CurrentAmbience => pendingAmbience;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetBootstrap()
        {
            instance = null;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnterStartupScene()
        {
            if (instance == null)
                OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        internal static bool IsDeckScene(string name) =>
            name is "PrototypeMovement" or "PrototypeForwardDeck" or "PrototypeCargoDeck" or "PrototypeAftDeck";

        private static void OnSceneLoaded(Scene loaded, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single)
                return;

            bool arena = loaded.name == "AlvidaArena";
            if (!arena && !IsDeckScene(loaded.name) && loaded.name != ShipMenus.MainScene)
            {
                if (instance != null)
                    instance.Leave();
                return;
            }

            if (instance == null)
            {
                instance = new GameObject("Ship Audio").AddComponent<ShipAudio>();
                DontDestroyOnLoad(instance.gameObject);
            }
            if (loaded.name == ShipMenus.MainScene)
            {
                instance.Leave();
                instance.scene = loaded;
                instance.SetMusic(Resources.Load<AudioClip>(ClipPath + "Adventure"));
                instance.pendingAmbience = Resources.Load<AudioClip>(ClipPath + "OpenDeck");
            }
            else
                instance.Enter(loaded, arena);
        }

        private void Awake()
        {
            music = CreateSource(loop: true);
            outgoingMusic = CreateSource(loop: true);
            ambience = CreateSource(loop: true);
            effects = CreateSource(loop: false);
            ui = CreateSource(loop: false);
            master = Mathf.Clamp01(PlayerPrefs.GetFloat(Preference + "Master", 1f));
            musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(Preference + "Music", 1f));
            effectsVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(Preference + "Effects", 1f));
            muted = PlayerPrefs.GetInt(Preference + "Muted", 0) != 0;
            ApplyMix();
            foreach (ShipCue cue in Enum.GetValues(typeof(ShipCue)))
                cues.Add(cue, Resources.Load<AudioClip>(ClipPath + cue));
        }

        private AudioSource CreateSource(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.volume = 0f;
            return source;
        }

        private void Enter(Scene loaded, bool arena)
        {
            Unbind();
            scene = loaded;
            run = FindAnyObjectByType<PrototypeRun>();
            if (run == null)
            {
                Leave();
                return;
            }

            if (session != run.State)
            {
                StopAll();
                session = run.State;
            }

            motor = run.GetComponent<LuffyMotor>();
            controls = run.GetComponent<LuffyInput>();
            run.GetComponent<LuffyCombat>().AttackStarted += OnAttack;
            run.GetComponent<LuffyPistol>().PhaseChanged += OnPistol;
            run.GetComponent<LuffyGatlingGun>().PhaseChanged += OnGatling;
            run.GetComponent<LuffyBazooka>().PhaseChanged += OnBazooka;
            run.GetComponent<LuffyDefense>().BulletReflected += OnGuard;
            if (arena && (boss = FindAnyObjectByType<AlvidaBoss>()) != null)
                boss.Defeated += OnVictory;

            SetMusic(Resources.Load<AudioClip>(ClipPath + (arena ? "Boss" : "Adventure")));
            pendingAmbience = Resources.Load<AudioClip>(ClipPath + (loaded.name == "PrototypeCargoDeck" ? "Cargo" : "OpenDeck"));
            stepRemaining = 0f;
        }

        private void Unbind()
        {
            if (boss != null)
                boss.Defeated -= OnVictory;
            boss = null;
            if (run == null)
                return;

            run.GetComponent<LuffyCombat>().AttackStarted -= OnAttack;
            run.GetComponent<LuffyPistol>().PhaseChanged -= OnPistol;
            run.GetComponent<LuffyGatlingGun>().PhaseChanged -= OnGatling;
            run.GetComponent<LuffyBazooka>().PhaseChanged -= OnBazooka;
            run.GetComponent<LuffyDefense>().BulletReflected -= OnGuard;
        }

        private void Leave()
        {
            Unbind();
            run = null;
            motor = null;
            controls = null;
            session = null;
            scene = default;
            StopAll();
        }

        private void StopAll()
        {
            StopLoop(music);
            StopLoop(outgoingMusic);
            StopLoop(ambience);
            effects.Stop();
            ui.Stop();
            musicEnvelope = outgoingEnvelope = ambienceEnvelope = 0f;
            victory = gameOver = false;
            victoryRemaining = -1f;
            pendingAmbience = null;
        }

        private static void StopLoop(AudioSource source)
        {
            source.Stop();
            source.clip = null;
            source.volume = 0f;
        }

        private void SetMusic(AudioClip clip)
        {
            if (music.clip == clip)
                return;

            StopLoop(outgoingMusic);
            (outgoingMusic, music) = (music, outgoingMusic);
            outgoingEnvelope = musicEnvelope;
            musicEnvelope = 0f;
            music.clip = clip;
            if (clip != null)
                music.Play();
        }

        private void Update()
        {
            if (!scene.IsValid())
                return;

            float dt = Time.unscaledDeltaTime;
            if (run != null && !gameOver && run.State.Phase == RunPhase.GameOver)
            {
                gameOver = true;
                effects.Stop();
                ui.Stop();
                PlayCue(ShipCue.GameOver);
            }

            if (victoryRemaining >= 0f)
            {
                victoryRemaining -= dt;
                if (victoryRemaining <= 0f)
                {
                    victoryRemaining = -1f;
                    PlayCue(ShipCue.Victory);
                }
            }

            bool finished = victory || gameOver;
            musicEnvelope = Mathf.MoveTowards(musicEnvelope, finished ? 0f : 1f, dt * 1.6f);
            outgoingEnvelope = Mathf.MoveTowards(outgoingEnvelope, 0f, dt * 1.6f);
            if (outgoingEnvelope == 0f && outgoingMusic.clip != null)
                StopLoop(outgoingMusic);
            if (finished && musicEnvelope == 0f && music.clip != null)
                StopLoop(music);

            bool sameAmbience = ambience.clip == pendingAmbience;
            ambienceEnvelope = Mathf.MoveTowards(ambienceEnvelope, sameAmbience && !finished ? 1f : 0f, dt * 2f);
            if (!sameAmbience && ambienceEnvelope == 0f)
            {
                StopLoop(ambience);
                ambience.clip = pendingAmbience;
                if (ambience.clip != null)
                    ambience.Play();
            }
            ApplyMix();

            if (run == null || ShipMenus.IsPaused)
                return;

            if (finished || run.IsLoading || run.State.Phase != RunPhase.Playing || !motor.IsWalking
                || Mathf.Abs(controls.Horizontal) < 0.01f)
            {
                stepRemaining = 0f;
                return;
            }

            stepRemaining -= Time.deltaTime;
            if (stepRemaining <= 0f)
            {
                PlayCue(ShipCue.Step);
                stepRemaining = 0.29f;
            }
        }

        public void SetVolumes(float masterGain, float musicGain, float effectsGain, bool silence)
        {
            master = Mathf.Clamp01(masterGain);
            musicVolume = Mathf.Clamp01(musicGain);
            effectsVolume = Mathf.Clamp01(effectsGain);
            muted = silence;
            ApplyMix();
            PlayerPrefs.SetFloat(Preference + "Master", master);
            PlayerPrefs.SetFloat(Preference + "Music", musicVolume);
            PlayerPrefs.SetFloat(Preference + "Effects", effectsVolume);
            PlayerPrefs.SetInt(Preference + "Muted", muted ? 1 : 0);
            PlayerPrefs.Save();
        }

        internal void SetPaused(bool paused)
        {
            if (paused)
                effects.Pause();
            else
                effects.UnPause();
            ApplyMix();
        }

        internal void PlayMenuClick() => PlayCue(ShipCue.Dialogue);

        private void ApplyMix()
        {
            float gain = muted ? 0f : master;
            float backgroundGain = gain * (ShipMenus.IsPaused ? 0.4f : 1f);
            music.volume = backgroundGain * musicVolume * MusicGain * musicEnvelope;
            outgoingMusic.volume = backgroundGain * musicVolume * MusicGain * outgoingEnvelope;
            ambience.volume = backgroundGain * effectsVolume * AmbienceGain * ambienceEnvelope;
            effects.volume = gain * effectsVolume * EffectsGain;
            ui.volume = gain * effectsVolume * UiGain;
        }

        internal static void Play(ShipCue cue, Component origin)
        {
            if (instance != null && origin.gameObject.scene == instance.scene)
                instance.PlayCue(cue);
        }

        private void PlayCue(ShipCue cue)
        {
            if (!cues.TryGetValue(cue, out var clip) || clip == null)
                return;
            bool interfaceCue = cue is ShipCue.Dialogue or ShipCue.ExitOpen or ShipCue.Exit
                or ShipCue.Pickup or ShipCue.Victory or ShipCue.GameOver;
            float gain = cue == ShipCue.Step ? 0.35f : cue == ShipCue.Victory ? 1f : 0.8f;
            (interfaceCue ? ui : effects).PlayOneShot(clip, gain);
            CuePlayed?.Invoke(cue);
        }

        private void OnAttack(AttackKind kind, float duration) =>
            PlayCue(kind is AttackKind.PunchA or AttackKind.PunchB or AttackKind.CrouchPunch ? ShipCue.Punch : ShipCue.Kick);

        private void OnPistol(PistolPhase phase)
        {
            if (phase == PistolPhase.Preparation)
                PlayCue(ShipCue.PistolReady);
            else if (phase == PistolPhase.Extension)
                PlayCue(ShipCue.PistolStretch);
        }

        private void OnGatling(GatlingPhase phase)
        {
            if (phase == GatlingPhase.Windup)
                PlayCue(ShipCue.Gatling);
        }

        private void OnBazooka(BazookaPhase phase)
        {
            if (phase == BazookaPhase.Preparation)
                PlayCue(ShipCue.BazookaReady);
            else if (phase == BazookaPhase.Extension)
                PlayCue(ShipCue.BazookaStretch);
        }

        private void OnGuard() => PlayCue(ShipCue.Guard);

        private void OnVictory()
        {
            if (victory)
                return;
            victory = true;
            victoryRemaining = 0.46f;
        }
    }
}
