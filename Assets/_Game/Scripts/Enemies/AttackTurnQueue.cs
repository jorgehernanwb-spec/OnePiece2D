using System.Collections.Generic;

namespace Game.Enemies
{
    public sealed class AttackTurnQueue<T>
    {
        private readonly LinkedList<T> waiting = new();
        private readonly HashSet<T> active = new();
        private double nextTurn;

        public int ActiveCount => active.Count;

        public bool TryAcquire(T member, double now, int maximum)
        {
            if (active.Contains(member))
                return true;

            if (!waiting.Contains(member))
                waiting.AddLast(member);

            if (active.Count >= maximum || now < nextTurn ||
                !EqualityComparer<T>.Default.Equals(waiting.First.Value, member))
                return false;

            waiting.RemoveFirst();
            active.Add(member);
            return true;
        }

        public void Release(T member, double now, float interval)
        {
            waiting.Remove(member);
            if (active.Remove(member))
                nextTurn = System.Math.Max(nextTurn, now + interval);
        }
    }
}
