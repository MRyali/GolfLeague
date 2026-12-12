using Microsoft.JSInterop;

namespace GolfLeagueApp.Services;

public sealed class LeagueAuthService(IConfiguration configuration, IJSRuntime js)
{
    public bool IsAuthenticated { get; private set; }

    public async Task InitializeAsync()
    {
        IsAuthenticated = await js.InvokeAsync<bool>("leagueSession.get");
    }

    public bool IsPasswordValid(string password)
    {
        var expected = configuration["LeagueAccess:Password"] ?? "";
        return expected.Length > 0 && string.Equals(password, expected, StringComparison.Ordinal);
    }

    public async Task LoginAsync()
    {
        await js.InvokeVoidAsync("leagueSession.set");
        IsAuthenticated = true;
    }

    public async Task LogoutAsync()
    {
        await js.InvokeVoidAsync("leagueSession.clear");
        IsAuthenticated = false;
    }
}
