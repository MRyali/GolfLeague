namespace GolfLeagueApp.Models
{
    public class Match
    {
        public string Date { get; set; } = "";
        public string Course { get; set; } = "";
        public string HomeTeam { get; set; } = "";
        public string AwayTeam { get; set; } = "";
        public string Result { get; set; } = "Upcoming";
    }
}
