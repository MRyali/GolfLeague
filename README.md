# Three-Putt Collective — Blazor starter

## Requirements
- .NET 10 SDK
- Visual Studio 2026, Rider, or VS Code with C# Dev Kit

## Run locally
From this directory:

```bash
dotnet restore
dotnet run
```

Open the localhost URL printed by the .NET CLI.

## Change the shared league password
Edit `appsettings.json`:

```json
{
  "LeagueAccess": {
    "Password": "your-new-password"
  }
}
```

This is a casual-access gate only. This standalone Blazor WebAssembly app downloads its client files to each visitor's browser, so the password can be discovered by a technically capable visitor. Do not use it to protect private personal information or sensitive league records.

## Update sample seasons
Edit `Services/LeagueDataService.cs`. The starter currently contains sample 2026 season data. Replace the sample teams, players, schedule, standings, announcements, and rules.

## Routes
- `/login` — password page
- `/home` — season index
- `/season/2026` — example season page

## Deployment note
This is a standalone WebAssembly app. For GitHub Pages, configure the base href and 404 fallback for the repository's deployment path (for example `/GolfLeague/`). For a root-domain host such as Cloudflare Pages, the default `/` base href is appropriate. Deployment workflow can be added once the hosting target is chosen.
