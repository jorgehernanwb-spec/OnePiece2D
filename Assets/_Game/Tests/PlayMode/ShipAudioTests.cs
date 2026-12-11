using System.Collections;
using System.Collections.Generic;
using Game.Audio;
using Game.Combat;
using Game.Enemies;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public sealed class ShipAudioTests
    {
        private const string Start = "Assets/_Game/Scenes/PrototypeMovement.unity";
        private const string Arena = "Assets/_Game/Scenes/AlvidaArena.unity";

        [UnityTest]
        public IEnumerator MusicSurvivesDeckHandoffsAndValidFinisherPlaysOnce()
        {
            yield return SceneManager.LoadSceneAsync(Start);
            var sound = Find<ShipAudio>();
            Assert.That(sound, Is.Not.Null);
            var adventure = sound.CurrentMusic;
            Assert.That(adventure.clip.name, Is.EqualTo("Adventure"));
            Assert.That(adventure.loop, Is.True);

            foreach (string deck in new[] { "PrototypeForwardDeck", "PrototypeCargoDeck", "PrototypeAftDeck", "AlvidaArena" })
            {
                string path = $"Assets/_Game/Scenes/{deck}.unity";
                Assert.That(Find<PrototypeRun>().TryAdvance(path), Is.True);
                yield return Until(() => SceneManager.GetActiveScene().path == path);
                Assert.That(Object.FindObjectsByType<ShipAudio>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
                Assert.That(Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
                if (path != Arena)
                    Assert.That(sound.CurrentMusic, Is.SameAs(adventure));
                Assert.That(sound.CurrentAmbience.name, Is.EqualTo(deck == "PrototypeCargoDeck" ? "Cargo" : "OpenDeck"));
            }

            Assert.That(sound.CurrentMusic.clip.name, Is.EqualTo("Boss"));
            Assert.That(sound.CurrentMusic, Is.Not.SameAs(adventure));
            var heard = new List<ShipCue>();
            sound.CuePlayed += RecordCue;
            try
            {
                var boss = Find<AlvidaBoss>();
                var player = Find<PrototypeRun>();
                var hitbox = player.GetComponentInChildren<AttackHitbox>();
                var strike = new AttackDefinition(1f, 0f, 1f, Vector2.zero, Vector2.one, 65f,
                    Vector2.zero, HitReaction.Stagger, 0f);
                boss.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0f));
                Assert.That(boss.Health, Is.EqualTo(1f));

                hitbox.BeginAttack();
                hitbox.SampleArea(strike, new Vector2(40f, 30f), Vector2.one, 1, HitDelivery.Bazooka);
                Assert.That(heard.Contains(ShipCue.BazookaHit) || heard.Contains(ShipCue.Victory), Is.False);
                Physics2D.SyncTransforms();
                Vector2 center = boss.GetComponent<BoxCollider2D>().bounds.center;
                hitbox.SampleArea(strike, center, Vector2.one, 1);
                Assert.That(heard.Contains(ShipCue.Hit), Is.False);
                hitbox.BeginAttack();
                hitbox.SampleArea(strike, center, Vector2.one, 1, HitDelivery.Bazooka);
                hitbox.SampleArea(strike, center, Vector2.one, 1, HitDelivery.Bazooka);
                hitbox.EndAttack();
                Assert.That(boss.State, Is.EqualTo(AlvidaBossState.Defeated));
                Assert.That(heard.FindAll(cue => cue == ShipCue.BazookaHit), Has.Count.EqualTo(1));
                Assert.That(heard.Contains(ShipCue.Victory), Is.False);
                yield return Until(() => heard.Contains(ShipCue.Victory) && player.State.Phase == RunPhase.LevelComplete);
                Assert.That(heard.FindAll(cue => cue == ShipCue.Victory), Has.Count.EqualTo(1));
                Assert.That(player.TryRestartCompletedLevel(), Is.True);
                yield return Until(() => SceneManager.GetActiveScene().path == Start);
                Assert.That(sound.CurrentMusic.clip.name, Is.EqualTo("Adventure"));
            }
            finally
            {
                sound.CuePlayed -= RecordCue;
            }

            void RecordCue(ShipCue cue) => heard.Add(cue);
        }

        [UnityTest]
        public IEnumerator GameOverCueAndNewRunResetAudio()
        {
            yield return SceneManager.LoadSceneAsync(Start);
            var sound = Find<ShipAudio>();
            var player = Find<PrototypeRun>();
            var heard = new List<ShipCue>();
            sound.CuePlayed += RecordCue;
            try
            {
                foreach (ShipCue cue in System.Enum.GetValues(typeof(ShipCue)))
                    Assert.That(Resources.Load<AudioClip>("ShipAudio/" + cue), Is.Not.Null, cue.ToString());

                Assert.That(player.State.LoseLife() && player.State.FinishRespawn(), Is.True);
                Assert.That(player.State.LoseLife() && player.State.FinishRespawn(), Is.True);
                Assert.That(player.State.LoseLife() && player.State.FinishFinalDefeat(), Is.True);
                yield return Until(() => heard.Contains(ShipCue.GameOver));
                Assert.That(heard.FindAll(cue => cue == ShipCue.GameOver), Has.Count.EqualTo(1));
                Assert.That(player.TryRestart(), Is.True);
                yield return Until(() => Find<PrototypeRun>() != player);
                Assert.That(Find<PrototypeRun>().State.Lives, Is.EqualTo(RunState.StartingLives));
                Assert.That(sound.CurrentMusic.clip.name, Is.EqualTo("Adventure"));
                Assert.That(heard.FindAll(cue => cue == ShipCue.GameOver), Has.Count.EqualTo(1));
            }
            finally
            {
                sound.CuePlayed -= RecordCue;
            }

            void RecordCue(ShipCue cue) => heard.Add(cue);
        }

        private static T Find<T>() where T : Object => Object.FindAnyObjectByType<T>();

        private static IEnumerator Until(System.Func<bool> condition)
        {
            double deadline = Time.realtimeSinceStartupAsDouble + 8d;
            while (!condition() && Time.realtimeSinceStartupAsDouble < deadline)
                yield return null;
            Assert.That(condition(), Is.True);
        }
    }
}
