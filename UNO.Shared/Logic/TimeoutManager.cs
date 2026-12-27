namespace UNO.Shared.Logic
{
    public class TimeoutManager
    {
        public int TurnSeconds { get; set; } = 30;

        public DateTime TurnStartTime { get; set; }

        public void StartTurnTimer()
        {
            TurnStartTime = DateTime.Now;
        }

        public int GetRemainingSeconds()
        {
            int elapsedSeconds = (int)(DateTime.Now - TurnStartTime).TotalSeconds;

            int remainingSeconds = TurnSeconds - elapsedSeconds;

            if (remainingSeconds < 0)
                return 0;

            return remainingSeconds;
        }

        public bool IsTimeExpired()
        {
            return GetRemainingSeconds() <= 0;
        }
    }
}