namespace GolfLeagueApp.Models
{
    public class Standing
    {
        public int Position { get; set; }
        public string Team { get; set; } = "";
        public int Played { get; set; }
        public int Points { get; set; }
    }
}
