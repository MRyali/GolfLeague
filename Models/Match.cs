namespace GolfLeagueApp.Models
{
    public class Match
    {
        public string Date { get; set; } = "";
        public string Course { get; set; } = "";
        public string RoundNumber { get; set; } = "";
        public string Format { get; set; } = "";
        public string Result { get; set; } = "Upcoming";
    }
}
