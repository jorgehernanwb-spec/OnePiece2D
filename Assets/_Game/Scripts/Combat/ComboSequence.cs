namespace Game.Combat
{
    public enum AttackButton { Punch, Kick }

    public enum ComboFinisher { None, Punch, ExtendedPunch, FrontKick, Sweep }

    public struct ComboSequence
    {
        private AttackButton previous;
        private double lastTime;
        public int Count { get; private set; }

        public ComboFinisher Advance(AttackButton button, double now, double window)
        {
            if (Count == 3 || now - lastTime > window)
                Count = 0;

            Count++;
            var finisher = Count < 3 ? ComboFinisher.None : (previous, button) switch
            {
                (AttackButton.Kick, AttackButton.Punch) => ComboFinisher.ExtendedPunch,
                (_, AttackButton.Punch) => ComboFinisher.Punch,
                (AttackButton.Punch, AttackButton.Kick) => ComboFinisher.FrontKick,
                _ => ComboFinisher.Sweep,
            };

            previous = button;
            lastTime = now;
            return finisher;
        }
    }

    public struct AttackBuffer
    {
        private AttackButton button;
        private double expiresAt;
        private bool pending;

        public void Queue(AttackButton input, double now, double lifetime)
        {
            button = input;
            expiresAt = now + lifetime;
            pending = true;
        }

        public bool TryPeek(double now, out AttackButton input)
        {
            pending &= now <= expiresAt;
            input = button;
            return pending;
        }

        public void Clear()
        {
            pending = false;
        }
    }
}
