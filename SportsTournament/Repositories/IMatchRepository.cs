using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Repositories;

/// <summary>
/// Q5 (ISP): focused data-access contract for matches only.
/// </summary>
public interface IMatchRepository : IGenericRepository<Match>
{
    /// <summary>Q4 (sorting + paging + dynamic Where): filtered fixture list.</summary>
    Task<List<MatchListItem>> GetFixturesAsync(MatchFilter filter);

    Task<int> CountFixturesAsync(MatchFilter filter);

    Task<List<Match>> GetScheduledAsync(int? tournamentId);

    /// <summary>Completed matches of one tournament - source of the points table.</summary>
    Task<List<Match>> GetCompletedByTournamentAsync(int tournamentId);

    /// <summary>Q4 (sorting + Take): latest results for the dashboard.</summary>
    Task<List<MatchListItem>> GetRecentResultsAsync(int take);

    /// <summary>Q4 (sorting + Take): next fixtures for the dashboard.</summary>
    Task<List<MatchListItem>> GetUpcomingAsync(int take);

    /// <summary>Q4 (grouping by status + count): dashboard chips.</summary>
    Task<Dictionary<string, int>> GetStatusCountsAsync();

    /// <summary>Q4 (grouping by tournament + count): played matches per tournament.</summary>
    Task<Dictionary<int, int>> GetPlayedCountsPerTournamentAsync();

    Task<List<MatchListItem>> GetByTeamAsync(int teamId);

    Task<Match?> GetWithTeamsAsync(int matchId);

    Task<int> CountAsync();
}
