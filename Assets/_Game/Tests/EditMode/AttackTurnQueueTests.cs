using Game.Enemies;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class AttackTurnQueueTests
    {
        [Test]
        public void FirstReadyWaiterGetsTheNextTurnRatherThanPreviousAttacker()
        {
            var turns = new AttackTurnQueue<string>();
            Assert.That(turns.TryAcquire("a", 0, 1), Is.True);
            Assert.That(turns.TryAcquire("b", 0.1, 1), Is.False);
            Assert.That(turns.TryAcquire("c", 0.2, 1), Is.False);
            turns.Release("a", 0.6, 0.22f);
            Assert.That(turns.TryAcquire("a", 0.7, 1), Is.False);
            Assert.That(turns.TryAcquire("b", 0.8, 1), Is.False);
            Assert.That(turns.TryAcquire("c", 0.9, 1), Is.False);
            Assert.That(turns.TryAcquire("b", 0.91, 1), Is.True);
            turns.Release("b", 1.5, 0.22f);
            Assert.That(turns.TryAcquire("c", 1.8, 1), Is.True);
            Assert.That(turns.ActiveCount, Is.EqualTo(1));
        }

        [Test]
        public void DroppedWaitersDoNotBlockTheQueueAndConcurrentLimitIsConfigurable()
        {
            var turns = new AttackTurnQueue<string>();
            Assert.That(turns.TryAcquire("a", 0, 2), Is.True);
            Assert.That(turns.TryAcquire("b", 0, 2), Is.True);
            Assert.That(turns.TryAcquire("c", 0, 2), Is.False);
            turns.Release("c", 0.1, 1f);
            turns.Release("a", 0.1, 0f);
            Assert.That(turns.TryAcquire("d", 0.2, 2), Is.True);
            Assert.That(turns.ActiveCount, Is.EqualTo(2));
        }
    }
}
