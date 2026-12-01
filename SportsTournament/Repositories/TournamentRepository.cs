using Microsoft.EntityFrameworkCore;
using SportsTournament.Data;

namespace SportsTournament.Repositories;

/// <summary>
/// Tournament data access. All LINQ runs against the EF Core DbSet.
/// </summary>
public class TournamentRepository : GenericRepository<Tournament>, ITournamentRepository
{
    public TournamentRepository(IDbContextFactory<ApplicationDbContext> factory)
        : base(factory)
    {
    }

    public async Task<List<Tournament>> GetAllOrderedAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 (method syntax): OrderByDescending + ThenBy sorting
        return await db.Tournaments.AsNoTracking()
            .OrderByDescending(t => t.StartDate)
            .ThenBy(t => t.Title)
            .ToListAsync();
    }

    public async Task<bool> TitleExistsAsync(string title, int? excludeTournamentId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 (quantifier): Any / existence check, used to block duplicate titles
        return await db.Tournaments
            .AnyAsync(t => t.Title.ToLower() == title.ToLower()
                           && (excludeTournamentId == null || t.TournamentId != excludeTournamentId));
    }

    public async Task<int> CountAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Tournaments.CountAsync();
    }

    public async Task<Dictionary<int, int>> GetTeamCountsPerTournamentAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 (GROUPING + AGGREGATION, query syntax): teams grouped by tournament
        var rows = await (from t in db.Teams
                          group t by t.TournamentId into g
                          select new { TournamentId = g.Key, Teams = g.Count() })
                         .ToListAsync();

        return rows.ToDictionary(r => r.TournamentId, r => r.Teams);
    }
}
