using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class RunProgressTests
    {
        [Test]
        public void ThreeLifeFlowRejectsDuplicateLossAndEarlyRestart()
        {
            var run = new RunState();
            Assert.That(run.Lives, Is.EqualTo(3));
            Assert.That(run.BeginRestart(), Is.False);
            for (int remaining = 2; remaining >= 0; remaining--)
            {
                Assert.That(run.LoseLife(), Is.True);
                Assert.That(run.Lives, Is.EqualTo(remaining));
                Assert.That(run.LoseLife(), Is.False);
                Assert.That(run.BeginRestart(), Is.False);
                if (remaining > 0)
                    Assert.That(run.FinishRespawn(), Is.True);
            }

            Assert.That(run.FinishRespawn(), Is.False);
            Assert.That(run.Phase, Is.EqualTo(RunPhase.FinalDefeat));
            Assert.That(run.FinishFinalDefeat(), Is.True);
            Assert.That(run.FinishFinalDefeat(), Is.False);
            Assert.That(run.BeginRestart(), Is.True);
            Assert.That(run.BeginRestart(), Is.False);
        }

        [Test]
        public void EnemyRecordsRetainHealthAndPreventDefeatedRespawns()
        {
            var progress = new RunProgress();
            Assert.That(progress.DeclareEnemy("pirate-a"), Is.True);
            Assert.That(progress.TryGetEnemy("pirate-a", out var pending), Is.True);
            Assert.That(pending.State, Is.EqualTo(EnemySpawnState.Pending));
            Assert.That(progress.RegisterSpawn("pirate-a", 85f), Is.True);
            Assert.That(progress.RecordHealth("pirate-a", 25f), Is.True);
            Assert.That(progress.RegisterSpawn("pirate-a", 85f), Is.False);
            Assert.That(progress.TryGetEnemy("pirate-a", out var injured), Is.True);
            Assert.That(injured.Health, Is.EqualTo(25f));
            Assert.That(progress.RecordHealth("pirate-a", 0f), Is.True);
            Assert.That(progress.RegisterSpawn("pirate-a", 85f), Is.False);
            Assert.That(progress.RecordHealth("pirate-a", 15f), Is.False);
            Assert.That(progress.TryGetEnemy("pirate-a", out var dead), Is.True);
            Assert.That(dead.State, Is.EqualTo(EnemySpawnState.Defeated));
        }

        [Test]
        public void ZoneWaveAndItemIdsAreIdempotentWithinEachRun()
        {
            var progress = new RunProgress();
            Assert.That(progress.CompleteZone("deck"), Is.True);
            Assert.That(progress.CompleteWave("pirate"), Is.True);
            Assert.That(progress.CompleteZone("deck"), Is.False);
            Assert.That(progress.CompleteWave("pirate"), Is.False);
            Assert.That(progress.RegisterItem("drop", Vector2.one, dropped: true), Is.True);
            Assert.That(progress.CollectItem("drop"), Is.True);
            Assert.That(progress.CollectItem("drop"), Is.False);
            Assert.That(progress.RegisterItem("drop", Vector2.zero, dropped: true), Is.False);
            Assert.That(progress.TryGetItem("drop", out var item), Is.True);
            Assert.That(item.Collected && item.Dropped, Is.True);
            Assert.That(item.Position, Is.EqualTo(Vector2.one));
            Assert.That(new RunProgress().IsZoneComplete("deck"), Is.False);
        }
    }
}
