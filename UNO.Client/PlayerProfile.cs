namespace UNO.Client
{
    public class PlayerProfile
    {
        public string PlayerName { get; set; } = "Oyuncu";
        public int PlayedGames { get; set; } = 0;
        public int WonGames { get; set; } = 0;
        public int TotalScore { get; set; } = 0;
        public int LastGameScore { get; set; } = 0;

        public int WinRate
        {
            get
            {
                if (PlayedGames == 0)
                    return 0;

                return (WonGames * 100) / PlayedGames;
            }
        }
    }
}