using Microsoft.EntityFrameworkCore;
using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Repositories;

/// <summary>
/// Player data access. All LINQ runs against the EF Core DbSet.
/// </summary>
public class PlayerRepository : GenericRepository<Player>, IPlayerRepository
{
    public PlayerRepository(IDbContextFactory<ApplicationDbContext> factory)
        : base(factory)
    {
    }

    // Q4 - LINQ METHOD SYNTAX (Where + Select): search players by name /
    // position / team, projected into a list DTO.
    public async Task<List<PlayerListItem>> SearchAsync(string? searchTerm, int? teamId)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var term = searchTerm?.Trim() ?? string.Empty;

        var query = db.Players.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(p => p.FullName.Contains(term) || p.Position.Contains(term));
        }

        if (teamId.HasValue)
        {
            query = query.Where(p => p.TeamId == teamId.Value);
        }

        return await query
            .OrderBy(p => p.TeamId)
            .ThenBy(p => p.JerseyNumber)
            .Select(p => new PlayerListItem(
                p.PlayerId, p.FullName, p.JerseyNumber, p.Position,
                p.Team!.Name, p.TeamId))
            .ToListAsync();
    }

    public async Task<List<Player>> GetByTeamAsync(int teamId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // squad ordered by jersey number (sorting demo)
        return await db.Players.AsNoTracking()
            .Where(p => p.TeamId == teamId)
            .OrderBy(p => p.JerseyNumber)
            .ToListAsync();
    }

    public async Task<bool> JerseyNumberExistsAsync(int teamId, int jerseyNumber, int? excludePlayerId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 (quantifier): Any - enforces the unique (TeamId, JerseyNumber) index
        // with a friendly business message before the database does.
        return await db.Players
            .AnyAsync(p => p.TeamId == teamId
                        && p.JerseyNumber == jerseyNumber
                        && (excludePlayerId == null || p.PlayerId != excludePlayerId));
    }

    public async Task<int> CountAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Players.CountAsync();
    }
}
