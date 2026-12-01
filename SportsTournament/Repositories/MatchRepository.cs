using Microsoft.EntityFrameworkCore;
using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Repositories;

/// <summary>
/// Match / fixture data access. All LINQ runs against the EF Core DbSet.
/// </summary>
public class MatchRepository : GenericRepository<Match>, IMatchRepository
{
    public MatchRepository(IDbContextFactory<ApplicationDbContext> factory)
        : base(factory)
    {
    }

    // Q4 - METHOD SYNTAX with dynamic Where filters (tournament / status /
    // date range), ORDER BY on the fixture date and SKIP/TAKE paging.
    public async Task<List<MatchListItem>> GetFixturesAsync(MatchFilter filter)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var query = db.Matches.AsNoTracking().AsQueryable();

        if (filter.TournamentId.HasValue)
        {
            query = query.Where(m => m.TournamentId == filter.TournamentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            query = query.Where(m => m.Status == filter.Status);
        }

        if (filter.From.HasValue)
        {
            query = query.Where(m => m.MatchDateTime >= filter.From.Value);
        }

        if (filter.To.HasValue)
        {
            query = query.Where(m => m.MatchDateTime < filter.To.Value.AddDays(1));
        }

        // Q4 - sorting: newest first or oldest first
        query = filter.NewestFirst
            ? query.OrderByDescending(m => m.MatchDateTime)
            : query.OrderBy(m => m.MatchDateTime);

        // Q4 - paging: Skip + Take
        return await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(m => new MatchListItem(
                m.MatchId, m.MatchDateTime, m.Venue, m.Status,
                m.HomeScore, m.AwayScore,
                m.HomeTeam!.Name, m.AwayTeam!.Name,
                m.Tournament!.Title, m.TournamentId,
                m.HomeTeamId, m.AwayTeamId))
            .ToListAsync();
    }

    public async Task<int> CountFixturesAsync(MatchFilter filter)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var query = db.Matches.AsQueryable();

        if (filter.TournamentId.HasValue)
        {
            query = query.Where(m => m.TournamentId == filter.TournamentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            query = query.Where(m => m.Status == filter.Status);
        }

        if (filter.From.HasValue)
        {
            query = query.Where(m => m.MatchDateTime >= filter.From.Value);
        }

        if (filter.To.HasValue)
        {
            query = query.Where(m => m.MatchDateTime < filter.To.Value.AddDays(1));
        }

        return await query.CountAsync();
    }

    public async Task<List<Match>> GetScheduledAsync(int? tournamentId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var query = db.Matches.AsNoTracking()
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .Where(m => m.Status == "Scheduled");

        if (tournamentId.HasValue)
        {
            query = query.Where(m => m.TournamentId == tournamentId.Value);
        }

        return await query.OrderBy(m => m.MatchDateTime).ToListAsync();
    }

    public async Task<List<Match>> GetCompletedByTournamentAsync(int tournamentId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        return await db.Matches.AsNoTracking()
            .Where(m => m.TournamentId == tournamentId && m.Status == "Completed")
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .OrderBy(m => m.MatchDateTime)
            .ToListAsync();
    }

    public async Task<List<MatchListItem>> GetRecentResultsAsync(int take)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 - sorting + Take: the latest completed matches
        return await db.Matches.AsNoTracking()
            .Where(m => m.Status == "Completed")
            .OrderByDescending(m => m.MatchDateTime)
            .Take(take)
            .Select(m => new MatchListItem(
                m.MatchId, m.MatchDateTime, m.Venue, m.Status,
                m.HomeScore, m.AwayScore,
                m.HomeTeam!.Name, m.AwayTeam!.Name,
                m.Tournament!.Title, m.TournamentId,
                m.HomeTeamId, m.AwayTeamId))
            .ToListAsync();
    }

    public async Task<List<MatchListItem>> GetUpcomingAsync(int take)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 - sorting + Take: the next scheduled fixtures
        return await db.Matches.AsNoTracking()
            .Where(m => m.Status == "Scheduled")
            .OrderBy(m => m.MatchDateTime)
            .Take(take)
            .Select(m => new MatchListItem(
                m.MatchId, m.MatchDateTime, m.Venue, m.Status,
                m.HomeScore, m.AwayScore,
                m.HomeTeam!.Name, m.AwayTeam!.Name,
                m.Tournament!.Title, m.TournamentId,
                m.HomeTeamId, m.AwayTeamId))
            .ToListAsync();
    }

    public async Task<Dictionary<string, int>> GetStatusCountsAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 - GROUPING + AGGREGATION (query syntax): matches grouped by status
        var rows = await (from m in db.Matches
                          group m by m.Status into g
                          select new { Status = g.Key, Total = g.Count() })
                         .ToListAsync();

        return rows.ToDictionary(r => r.Status, r => r.Total);
    }

    public async Task<Dictionary<int, int>> GetPlayedCountsPerTournamentAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 - GROUPING + AGGREGATION (query syntax): completed (played)
        // matches grouped by tournament
        var rows = await (from m in db.Matches
                          where m.Status == "Completed"
                          group m by m.TournamentId into g
                          select new { TournamentId = g.Key, Played = g.Count() })
                         .ToListAsync();

        return rows.ToDictionary(r => r.TournamentId, r => r.Played);
    }

    public async Task<List<MatchListItem>> GetByTeamAsync(int teamId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        return await db.Matches.AsNoTracking()
            .Where(m => m.HomeTeamId == teamId || m.AwayTeamId == teamId)
            .OrderByDescending(m => m.MatchDateTime)
            .Select(m => new MatchListItem(
                m.MatchId, m.MatchDateTime, m.Venue, m.Status,
                m.HomeScore, m.AwayScore,
                m.HomeTeam!.Name, m.AwayTeam!.Name,
                m.Tournament!.Title, m.TournamentId,
                m.HomeTeamId, m.AwayTeamId))
            .ToListAsync();
    }

    public async Task<Match?> GetWithTeamsAsync(int matchId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Q4 (lookup): FirstOrDefault with loaded navigation properties
        return await db.Matches
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .Include(m => m.Tournament)
            .FirstOrDefaultAsync(m => m.MatchId == matchId);
    }

    public async Task<int> CountAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Matches.CountAsync();
    }
}
