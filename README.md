# Sports Tournament and Team Management System

**CS-284L Visual Programming Lab Task - 20 November 2026 - Air University Islamabad**

A complete Blazor Web App (Interactive Server / Blazor Server) + SQL Server + EF Core
Code First + LINQ implementation, organised around the five assessed questions.

---

## 1. Prerequisites

| Tool | Notes |
|---|---|
| .NET 8 SDK (or newer) | `dotnet --version` should print 8.x or 9.x |
| SQL Server | LocalDB (installed with Visual Studio), SQL Server Express, or full SQL Server |
| Optional: `dotnet-ef` | only needed if you want to create NEW migrations: `dotnet tool install --global dotnet-ef` |
| Optional: SSMS | to inspect the `SportsTournamentDb` tables during the demo |

## 2. Configure the connection string

The connection string is in `SportsTournament/appsettings.json` (server-side only -
never exposed to the browser). The default targets **LocalDB**:

```
Server=(localdb)\MSSQLLocalDB;Database=SportsTournamentDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

If you use **SQL Server Express** or a named local instance, change it to something like:

```
Server=localhost\SQLEXPRESS;Database=SportsTournamentDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

(No private credentials are committed in this project; if you switch to SQL
authentication, replace the string before submitting or remove the password.)

## 3. Run the application

```bash
dotnet restore
dotnet run --project SportsTournament
```

Then open `http://localhost:5271`.

On first start the app **automatically applies the InitialCreate migration**
(`Database.MigrateAsync()` in `SeederService`) and seeds demo data
(1 ongoing football league with 6 teams / 36 players / 9 matches, plus an upcoming
cricket cup). If SQL Server is not reachable, the error is logged and the app still
starts - fix the connection and run `dotnet ef database update` manually if needed.

A pre-generated idempotent SQL script of the migration is included at
`database/InitialCreate.sql` (evidence of the migration + can be applied by hand
against SQL Server instead of `dotnet ef database update`).

Useful EF commands (optional):

```bash
dotnet ef database update --project SportsTournament   # apply migrations manually
dotnet ef migrations add <Name> --project SportsTournament   # add a new migration
dotnet ef migrations script --project SportsTournament       # print the SQL script
```

---

## 4. Question-by-question mapping (where each mark lives)

### Q1 - Blazor Application Design and Frontend (10)

| Item | Where |
|---|---|
| Coherent project structure | Solution `SportsTournament.sln` - one Blazor Web App with Data / Repositories / Services / Components layers |
| Navigation menu + correct @page routes + route parameter | `Components/Layout/NavMenu.razor`; routes: `/`, `/tournaments`, `/teams`, `/teams/{Id:int}` (route parameter), `/players`, `/matches`, `/match-results`, `/points-table`, `/about` |
| Dashboard with statistics/cards | `Components/Pages/Dashboard.razor` (5 stat cards, status chips, tournament overview, next fixtures, recent results) |
| Forms and data tables | Teams / Players / Matches pages use EditForm + data tables; Result Entry page records scores |
| Validation and feedback | Data annotations on entities (`Data/*.cs`), custom `TournamentDateRangeAttribute`, `DataAnnotationsValidator` + `ValidationMessage` in every form, business-rule error banners, delete confirmations |

### Q2 - ORM, EF Core and Database Design (10)

| Item | Where |
|---|---|
| Entity classes | `Data/Tournament.cs`, `Data/Team.cs`, `Data/Player.cs`, `Data/Match.cs` |
| Keys, FKs, navigation properties | Entities + Fluent API in `Data/ApplicationDbContext.cs` (1-to-many Tournament->Teams, Tournament->Matches, Team->Players, Match->2 Teams; `Restrict` on team-match FKs, cascade elsewhere; unique index on (TeamId, JerseyNumber)) |
| DbContext + DbSets | `Data/ApplicationDbContext.cs` (DbSet<Tournament/Team/Player/Match>) |
| SQL Server provider + connection string | `SportsTournament.csproj` (Microsoft.EntityFrameworkCore.SqlServer 8.0.11), `appsettings.json`, `Program.cs` (`UseSqlServer`) |
| Migration + database updated | `SportsTournament/Migrations/` (InitialCreate), auto-applied by `SeederService.SeedAsync()` on startup |

### Q3 - CRUD and Database Persistence (10)

| Item | Where |
|---|---|
| Create | `TeamService.AddTeamAsync`, `PlayerService.AddPlayerAsync`, `TournamentService.AddTournamentAsync`, `MatchService.AddMatchAsync` -> `GenericRepository.AddAsync` |
| Read | All list pages load from the DbContext via repositories (never from local in-memory lists) |
| Update | `Update*Async` services; Edit buttons on every page |
| Delete + validation/confirmation | JS `confirm()` dialog on every page; `TeamService.DeleteTeamAsync` refuses to delete teams that still have matches; cascades configured in the DbContext |
| Persistence verification + error handling | Data lives in SQL Server only (restarting the app / refreshing the page keeps it); `DbUpdateException` handling in services; friendly error banners |

### Q4 - LINQ Implementation (10)

| Required feature | Where |
|---|---|
| Query syntax | `TeamRepository.GetByTournamentAsync` (`from...where...orderby...select`), `MatchRepository.GetStatusCountsAsync` + `GetPlayedCountsPerTournamentAsync` + `TournamentRepository.GetTeamCountsPerTournamentAsync` (query-syntax `group by`) |
| Method syntax Where/Select | `TeamRepository.SearchAsync`, `PlayerRepository.SearchAsync` (search teams/players with projection) |
| Sorting and paging | `MatchRepository.GetFixturesAsync` - dynamic `Where` filters, `OrderBy`/`OrderByDescending`, `Skip`/`Take` (Matches page) |
| Grouping and aggregation | Dashboard groupings (teams/matches per tournament, status counts), `PointsTableService.GetTableAsync` |
| Points table calculations | `PointsTableService.GetTableAsync` - SelectMany + GroupBy + Sum/Count, W/D/L, GF/GA/GD/Pts |
| Any / FirstOrDefault | `TeamRepository.NameExistsAsync` / `HasMatchesAsync`, `PlayerRepository.JerseyNumberExistsAsync` (Any), `MatchRepository.GetWithTeamsAsync`, `MatchService.SaveResultAsync` (FirstOrDefault) |

Scoring rule: **Win = 3 points, Draw = 1 point, Loss = 0 points** - implemented once
in `StandardScoringRule` and applied consistently by the points table.

### Q5 - SOLID Principles and Dependency Injection (10)

| Item | Where |
|---|---|
| SRP | Repositories = data access only; Services = business rules only; Razor = UI only |
| Interfaces + DIP | Services receive `ITournamentRepository`/`ITeamRepository`/`IPlayerRepository`/`IMatchRepository` via constructor injection; pages receive `ITournamentService` etc. via `@inject` |
| OCP + LSP | `GenericRepository<T>` extended (not modified) by entity repositories; `IScoringRule`/`StandardScoringRule` - swap the rule without changing consumers |
| ISP | Four focused repository interfaces instead of one god interface |
| DI registration | `Program.cs` - DbContext factory, generic + entity repositories, all services, scoring rule |
| Comments + architecture explanation | Inline `Q1`...`Q5` comments throughout the code plus the About page (`/about`) |

---

## 5. Suggested evaluation demo script

1. **Dashboard** - show the stat cards and tournament overview (refresh proves the data persists in SQL Server).
2. **CRUD** - create a team, edit its coach, delete it; try deleting a team that still has matches (blocked with a friendly message).
3. **Match flow** - schedule a fixture on Matches (note the tournament/date validation), record its score on Match Result Entry, then open Points Table and point out the recalculated row.
4. **LINQ** - search teams live (method syntax), filter fixtures by tournament/status/date and page through them (Skip/Take), open Points Table (GroupBy/aggregation), show TeamRepository.GetByTournamentAsync for query syntax.
5. **SQL Server** - open SSMS and show the `SportsTournamentDb` tables (Tournaments, Teams, Players, Matches) with the rows created during the demo.

Screenshots to capture for submission: dashboard, a create/edit/delete sequence,
result entry + points table, and the SSMS table view.

## 6. Be ready to explain (viva)

- How `DbContext`, `DbSet<T>` and the connection string cooperate.
- What the InitialCreate migration contains and why `Database.MigrateAsync()` runs at startup.
- How `Program.cs` registers the repository/service layers and how constructor injection flows into the Razor components.
- Which SOLID principle each file demonstrates (the About page lists them).
- How the points table LINQ query works (SelectMany -> GroupBy -> aggregation -> ordering).
