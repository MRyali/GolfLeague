namespace GolfLeagueApp.Models
{
    public class Team
    {
        public string Name { get; set; } = "";
        public string Captain { get; set; } = "";
        public List<string> Players { get; set; } = [];
    }
}
