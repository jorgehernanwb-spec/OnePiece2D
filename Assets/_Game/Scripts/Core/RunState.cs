namespace Game
{
    public enum RunPhase { Playing, Respawning, FinalDefeat, GameOver, Restarting, LevelComplete, VictoryRestarting }

    public sealed class RunState
    {
        public const int StartingLives = 3;
        public int Lives { get; private set; } = StartingLives;
        public RunPhase Phase { get; private set; }

        public bool LoseLife()
        {
            if (Phase != RunPhase.Playing)
                return false;

            Lives--;
            Phase = Lives > 0 ? RunPhase.Respawning : RunPhase.FinalDefeat;
            return true;
        }

        public bool FinishRespawn() => ChangePhase(RunPhase.Respawning, RunPhase.Playing);
        public bool FinishFinalDefeat() => ChangePhase(RunPhase.FinalDefeat, RunPhase.GameOver);
        public bool BeginRestart() => ChangePhase(RunPhase.GameOver, RunPhase.Restarting);
        internal bool CompleteLevel() => ChangePhase(RunPhase.Playing, RunPhase.LevelComplete);
        internal bool BeginCompletedLevelRestart() => ChangePhase(RunPhase.LevelComplete, RunPhase.VictoryRestarting);

        private bool ChangePhase(RunPhase expected, RunPhase next)
        {
            if (Phase != expected)
                return false;

            Phase = next;
            return true;
        }
    }
}
