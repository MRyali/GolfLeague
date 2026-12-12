namespace GolfLeagueApp.Models
{
    public class Season
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Dates { get; set; } = "";
        public string Description { get; set; } = "";
        public List<Team> Teams { get; set; } = [];
        public List<Match> Matches { get; set; } = [];
        public List<Standing> Standings { get; set; } = [];
        public List<Announcement> Announcements { get; set; } = [];
        public List<string> Rules { get; set; } = [];
    }
}
