using GolfLeagueApp;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using GolfLeagueApp;
using GolfLeagueApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<LeagueAuthService>();
builder.Services.AddSingleton<LeagueDataService>();

await builder.Build().RunAsync();
