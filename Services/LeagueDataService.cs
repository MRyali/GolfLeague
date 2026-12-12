using GolfLeagueApp.Models;

namespace GolfLeagueApp.Services;

public sealed class LeagueDataService
{
    // Replace this sample data with your actual season, teams, and players.
    private readonly List<Season> seasons =
    [
        new Season
        {
            Id = 2026,
            Name = "Season One",
            Dates = "2026 Season",
            Description = "The inaugural season of the Three-Putt Collective.",
            Teams =
            [
                new Team { Name = "The Fairway Club", Captain = "Captain TBD", Players = ["Player One", "Player Two", "Player Three"] },
                new Team { Name = "The Pin Seekers", Captain = "Captain TBD", Players = ["Player Four", "Player Five", "Player Six"] },
                new Team { Name = "The Turn Dogs", Captain = "Captain TBD", Players = ["Player Seven", "Player Eight", "Player Nine"] }
            ],
            Matches =
            [
                new Match { Date = "TBD", Course = "Course TBD", HomeTeam = "The Fairway Club", AwayTeam = "The Pin Seekers" },
                new Match { Date = "TBD", Course = "Course TBD", HomeTeam = "The Turn Dogs", AwayTeam = "The Fairway Club" }
            ],
            Standings =
            [
                new Standing { Position = 1, Team = "The Fairway Club", Played = 0, Points = 0 },
                new Standing { Position = 2, Team = "The Pin Seekers", Played = 0, Points = 0 },
                new Standing { Position = 3, Team = "The Turn Dogs", Played = 0, Points = 0 }
            ],
            Announcements =
            [
                new Announcement { Date = "Season One", Title = "Welcome to the Collective", Body = "The inaugural season is taking shape. Check back here for draft details, schedules, and league updates." }
            ],
            Rules =
            [
                "Play with integrity, respect, and good pace.",
                "Post scores and match results promptly after each round.",
                "Resolve rules questions using the applicable Rules of Golf and the league's published local rules.",
                "The commissioner will publish any season-specific format and scoring details before play begins."
            ]
        }
    ];

    public IReadOnlyList<Season> GetSeasons() => seasons;
    public Season? GetSeason(int id) => seasons.FirstOrDefault(s => s.Id == id);
}
