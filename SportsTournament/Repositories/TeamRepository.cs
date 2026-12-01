using Microsoft.EntityFrameworkCore;
using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Repositories;

/// <summary>
/// Team data access. All LINQ runs against the EF Core DbSet.
/// </summary>
public class TeamRepository : GenericRepository<Team>, ITeamRepository
{
    public TeamRepository(IDbContextFactory<ApplicationDbContext> factory)
        : base(factory)
    {
    }

    // Q4 - LINQ QUERY SYNTAX (from ... where ... orderby ... select):
    // "select teams from a selected tournament" - the required query-syntax example.
    public async Task<List<Team>> GetByTournamentAsync(int tournamentId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var query = from t in db.Teams
                    where t.TournamentId == tournamentId
                    orderby t.Name
                    select t;

        return await query.AsNoTracking().ToListAsync();
    }

    // Q4 - LINQ METHOD SYNTAX (Where + Select): free-text search, tournament
    // filter and projection into a UI-friendly DTO.
    public async Task<List<TeamListItem>> SearchAsync(string? searchTerm, int? tournamentId)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var term = searchTerm?.Trim() ?? string.Empty;

        var query = db.Teams.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(t => t.Name.Contains(term)
                                  || t.City.Contains(term)
                                  || t.Coach.Contains(term));
        }

        if (tournamentId.HasValue)
        {
            query = query.Where(t => t.TournamentId == tournamentId.Value);
        }

        return await query
            .OrderBy(t => t.Name)
            .Select(t => new TeamListItem(
                t.TeamId, t.Name, t.City, t.Coach,
                t.Tournament!.Title, t.Players.Count(), t.TournamentId))
            .ToListAsync();
    }

    public async Task<Team?> GetWithTournamentAsync(int teamId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 (lookup): FirstOrDefault - used by the team details page
        return await db.Teams.AsNoTracking()
            .Include(t => t.Tournament)
            .FirstOrDefaultAsync(t => t.TeamId == teamId);
    }

    public async Task<List<TeamOption>> GetOptionsAsync(int? tournamentId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var query = db.Teams.AsNoTracking().AsQueryable();
        if (tournamentId.HasValue)
        {
            query = query.Where(t => t.TournamentId == tournamentId.Value);
        }

        return await query
            .OrderBy(t => t.Name)
            .Select(t => new TeamOption(t.TeamId, t.Name))
            .ToListAsync();
    }

    public async Task<bool> NameExistsAsync(int tournamentId, string name, int? excludeTeamId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 (quantifier): Any - duplicate team name inside the same tournament
        return await db.Teams
            .AnyAsync(t => t.TournamentId == tournamentId
                        && t.Name.ToLower() == name.ToLower()
                        && (excludeTeamId == null || t.TeamId != excludeTeamId));
    }

    public async Task<bool> ExistsInTournamentAsync(int teamId, int tournamentId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 (quantifier): Any - the two teams of a fixture must belong to the same tournament
        return await db.Teams.AnyAsync(t => t.TeamId == teamId && t.TournamentId == tournamentId);
    }

    public async Task<bool> HasMatchesAsync(int teamId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 (quantifier): Any - delete validation for teams with fixtures
        return await db.Matches
            .AnyAsync(m => m.HomeTeamId == teamId || m.AwayTeamId == teamId);
    }

    public async Task<int> CountAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Teams.CountAsync();
    }
}
