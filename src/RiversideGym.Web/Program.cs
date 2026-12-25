using Microsoft.EntityFrameworkCore;
using RiversideGym.Core.Common;
using RiversideGym.Core.Cutover;
using RiversideGym.Core.Members;
using RiversideGym.Infrastructure;
using RiversideGym.Infrastructure.Persistence;
using RiversideGym.Web.Components;
using RiversideGym.Web.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Gym");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'Gym' is not set. Use user secrets or the ConnectionStrings__Gym environment variable (see README).");
}

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ICurrentUser, UnauthenticatedUser>();
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<CutoverService>();

builder.Services.AddOptions<LegacyAppOptions>()
    .BindConfiguration(LegacyAppOptions.Section)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddHealthChecks().AddDbContextCheck<GymDbContext>();

var app = builder.Build();

// Convenient for local runs and docker compose. In a real deployment, migrations are applied as a
// reviewed step: CI publishes an idempotent SQL script (see .github/workflows/ci.yml).
if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    var factory = app.Services.GetRequiredService<IDbContextFactory<GymDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.MigrateAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.MapHealthChecks("/health");

await app.RunAsync();

/// <summary>Exposed so integration tests can host the app with WebApplicationFactory.</summary>
public partial class Program;
