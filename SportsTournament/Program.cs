using Microsoft.EntityFrameworkCore;
using SportsTournament.Components;
using SportsTournament.Data;
using SportsTournament.Repositories;
using SportsTournament.Services;
using SportsTournament.Services.Scoring;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Q1: Blazor Web App using Interactive Server render mode (Blazor Server).
// ---------------------------------------------------------------------------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ---------------------------------------------------------------------------
// Q2: EF Core Code First + SQL Server provider.
//     The connection string lives in appsettings.json (never in browser-side
//     code). A DbContext FACTORY is used so every repository operation gets a
//     short-lived context - the recommended pattern for Blazor Server apps.
// ---------------------------------------------------------------------------
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SportsTournamentDb")));

// ---------------------------------------------------------------------------
// Q5 (SRP + ISP + OCP): repository layer - data access only.
//     GenericRepository<T> is open for extension (OCP); each entity gets a
//     small, focused interface (ISP); UI code never touches repositories.
// ---------------------------------------------------------------------------
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ITournamentRepository, TournamentRepository>();
builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
builder.Services.AddScoped<IMatchRepository, MatchRepository>();

// ---------------------------------------------------------------------------
// Q5 (DIP + SRP): business service layer. Services depend on repository
//     ABSTRACTIONS through constructor injection - never on DbContext directly.
//     Razor components depend only on service interfaces (@inject).
// ---------------------------------------------------------------------------
builder.Services.AddScoped<ITournamentService, TournamentService>();
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<IMatchService, MatchService>();
builder.Services.AddScoped<IPointsTableService, PointsTableService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<ISeederService, SeederService>();

// ---------------------------------------------------------------------------
// Q5 (OCP + LSP): the scoring rule is an abstraction. A different points
//     system (e.g. win = 2 points) only needs a new IScoringRule implementation
//     registered here - no existing class changes (OCP) - and any
//     implementation can be substituted wherever the interface is used (LSP).
// ---------------------------------------------------------------------------
builder.Services.AddScoped<IScoringRule, StandardScoringRule>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// ---------------------------------------------------------------------------
// Q2/Q3: apply migrations and seed demo data on first run, so the database is
// "successfully updated" without any manual step. Errors are logged, not
// thrown, so the app still starts when SQL Server is temporarily offline.
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    try
    {
        var seeder = scope.ServiceProvider.GetRequiredService<ISeederService>();
        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex,
            "Could not migrate/seed the database. Make sure SQL Server (or LocalDB) is running and " +
            "the connection string in appsettings.json is correct, then run 'dotnet ef database update'.");
    }
}

app.Run();
