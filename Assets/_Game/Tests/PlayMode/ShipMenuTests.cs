using System;
using System.Collections;
using Game.Audio;
using Game.Combat;
using Game.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Game.Tests.PlayMode
{
    public sealed class ShipMenuTests
    {
        private Keyboard keyboard;
        private InputSettings.BackgroundBehavior oldFocus;
        private InputSettings.EditorInputBehaviorInPlayMode oldRouting;

        [SetUp]
        public void Setup()
        {
            oldFocus = InputSystem.settings.backgroundBehavior;
            oldRouting = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>();
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = oldFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = oldRouting;
            yield return SceneManager.LoadSceneAsync(ShipMenus.MainScene);
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator MainMenuIsFirstAndStartsOneFreshRun()
        {
            Assert.That(SceneUtility.GetScenePathByBuildIndex(0), Does.EndWith("/ShipMainMenu.unity"));
            yield return SceneManager.LoadSceneAsync(0);
            Assert.That(Find<PrototypeRun>(), Is.Null);
            var audio = Find<ShipAudio>();
            Assert.That(audio.CurrentMusic.clip.name, Is.EqualTo("Adventure"));
            AssertSingletons();

            yield return Tap(Key.Enter);
            yield return Until(() => Find<PrototypeRun>() != null);
            AssertFreshRun();
            Assert.That(Find<ShipAudio>(), Is.SameAs(audio));
            AssertSingletons();
        }

        [UnityTest]
        public IEnumerator PauseFreezesRunAndIgnoresCombatAndDialogueInput()
        {
            yield return SceneManager.LoadSceneAsync("PrototypeMovement");
            var run = Find<PrototypeRun>();
            var motor = run.GetComponent<LuffyMotor>();
            var story = run.GetComponent<DeckStory>();
            var defense = run.GetComponent<LuffyDefense>();
            var powers = run.GetComponent<LuffySpecialPowers>();
            var combat = run.GetComponent<LuffyCombat>();
            yield return Until(() => motor.IsGrounded && story.ActiveId != null);

            yield return Tap(Key.Escape);
            Assert.That(Time.timeScale, Is.Zero);
            double time = Time.timeAsDouble;
            Vector3 position = run.transform.position;
            float hp = defense.Health;
            float energy = powers.Energy;
            var cooldown = powers.Inspect(SpecialPower.Pistol);
            var progress = run.Progress;
            int line = story.LineIndex;

            yield return Tap(Key.J, Key.K, Key.U, Key.I, Key.L, Key.F, Key.E, Key.Space, Key.D, Key.F6, Key.F7, Key.F8);
            yield return new WaitForSecondsRealtime(0.12f);
            Assert.That(Time.timeAsDouble, Is.EqualTo(time));
            Assert.That(run.transform.position, Is.EqualTo(position));
            Assert.That(defense.Health, Is.EqualTo(hp));
            Assert.That(powers.Energy, Is.EqualTo(energy));
            Assert.That(powers.Inspect(SpecialPower.Pistol), Is.EqualTo(cooldown));
            Assert.That(run.State.Lives, Is.EqualTo(3));
            Assert.That(run.Progress, Is.SameAs(progress));
            Assert.That(story.LineIndex, Is.EqualTo(line));

            yield return Tap(Key.Enter);
            yield return new WaitForSeconds(0.10f);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(combat.IsAttacking, Is.False);
            Assert.That(run.GetComponent<LuffyPistol>().Phase, Is.EqualTo(PistolPhase.Idle));
            Assert.That(story.LineIndex, Is.EqualTo(line));
            Assert.That(run.transform.position.y, Is.EqualTo(position.y).Within(0.03f));
        }

        [UnityTest]
        public IEnumerator AudioMenuAppliesAndReloadsPreferences()
        {
            yield return SceneManager.LoadSceneAsync(ShipMenus.MainScene);
            var audio = Find<ShipAudio>();
            float master = audio.MasterVolume;
            float music = audio.MusicVolume;
            float effects = audio.EffectsVolume;
            bool muted = audio.Muted;

            try
            {
                audio.SetVolumes(1f, 1f, 1f, false);
                yield return Tap(Key.DownArrow);
                yield return Tap(Key.DownArrow);
                yield return Tap(Key.Enter);
                yield return Tap(Key.LeftArrow);
                yield return Tap(Key.DownArrow);
                yield return Tap(Key.LeftArrow);
                yield return Tap(Key.DownArrow);
                yield return Tap(Key.LeftArrow);
                Assert.That(audio.MasterVolume, Is.EqualTo(0.95f).Within(0.0001f));
                Assert.That(audio.MusicVolume, Is.EqualTo(0.95f).Within(0.0001f));
                Assert.That(audio.EffectsVolume, Is.EqualTo(0.95f).Within(0.0001f));

                yield return Tap(Key.DownArrow);
                yield return Tap(Key.Enter);
                Assert.That(audio.Muted, Is.True);
                Assert.That(audio.CurrentMusic.volume, Is.Zero);
                Object.Destroy(audio.gameObject);
                yield return null;
                yield return SceneManager.LoadSceneAsync(ShipMenus.MainScene);
                audio = Find<ShipAudio>();
                Assert.That(audio.Muted, Is.True);
                Assert.That(audio.MasterVolume, Is.EqualTo(0.95f).Within(0.0001f));
                Assert.That(audio.MusicVolume, Is.EqualTo(0.95f).Within(0.0001f));
                Assert.That(audio.EffectsVolume, Is.EqualTo(0.95f).Within(0.0001f));

                yield return Tap(Key.DownArrow);
                yield return Tap(Key.DownArrow);
                yield return Tap(Key.Enter);
                yield return Tap(Key.UpArrow);
                yield return Tap(Key.UpArrow);
                yield return Tap(Key.Enter);
                Assert.That(audio.Muted, Is.False);
                Assert.That(audio.MasterVolume, Is.EqualTo(1f));
                Assert.That(audio.MusicVolume, Is.EqualTo(1f));
                Assert.That(audio.EffectsVolume, Is.EqualTo(1f));
            }
            finally
            {
                if (Find<ShipAudio>() is ShipAudio current)
                    current.SetVolumes(master, music, effects, muted);
            }
        }

        [UnityTest]
        public IEnumerator RestartAndReturnDiscardTheOldRun()
        {
            yield return SceneManager.LoadSceneAsync("PrototypeAftDeck");
            var old = Find<PrototypeRun>();
            old.State.LoseLife();
            old.State.FinishRespawn();
            old.Progress.CompleteConversation("menu-test");
            yield return Tap(Key.Escape);
            yield return Tap(Key.UpArrow);
            yield return Tap(Key.UpArrow);
            yield return Tap(Key.Enter);
            yield return Until(() => SceneManager.GetActiveScene().name == "PrototypeMovement");
            AssertFreshRun();
            Assert.That(Find<PrototypeRun>().Progress.IsConversationComplete("menu-test"), Is.False);
            AssertSingletons();

            yield return Tap(Key.Escape);
            yield return Tap(Key.UpArrow);
            yield return Tap(Key.Enter);
            yield return Until(() => SceneManager.GetActiveScene().name == ShipMenus.MainScene);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(Find<PrototypeRun>(), Is.Null);
            AssertSingletons();
            yield return Tap(Key.Enter);
            yield return Until(() => Find<PrototypeRun>() != null);
            AssertFreshRun();
            AssertSingletons();
        }

        [UnityTest]
        public IEnumerator EscapeDoesNotReplaceGameOverOrVictory()
        {
            yield return SceneManager.LoadSceneAsync("PrototypeMovement");
            var run = Find<PrototypeRun>();
            Assert.That(run.State.LoseLife() && run.State.FinishRespawn(), Is.True);
            Assert.That(run.State.LoseLife() && run.State.FinishRespawn(), Is.True);
            Assert.That(run.State.LoseLife() && run.State.FinishFinalDefeat(), Is.True);
            yield return Tap(Key.Escape);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            yield return Tap(Key.R);
            yield return Until(() => Find<PrototypeRun>() != run);
            AssertFreshRun();

            yield return SceneManager.LoadSceneAsync("AlvidaArena");
            run = Find<PrototypeRun>();
            Assert.That(run.State.CompleteLevel(), Is.True);
            yield return Tap(Key.Escape);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(run.State.Phase, Is.EqualTo(RunPhase.LevelComplete));
        }

        private IEnumerator Tap(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
        }

        private static IEnumerator Until(Func<bool> condition)
        {
            double deadline = Time.realtimeSinceStartupAsDouble + 8d;
            while (!condition() && Time.realtimeSinceStartupAsDouble < deadline)
                yield return null;
            Assert.That(condition(), Is.True);
        }

        private static void AssertFreshRun()
        {
            var run = Find<PrototypeRun>();
            Assert.That(run.gameObject.scene.name, Is.EqualTo("PrototypeMovement"));
            Assert.That(run.State.Phase, Is.EqualTo(RunPhase.Playing));
            Assert.That(run.State.Lives, Is.EqualTo(RunState.StartingLives));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        private static void AssertSingletons()
        {
            Assert.That(Object.FindObjectsByType<ShipAudio>(), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<AudioListener>(), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<ShipMenus>(), Has.Length.EqualTo(1));
        }

        private static T Find<T>() where T : Object => Object.FindAnyObjectByType<T>();
    }
}
