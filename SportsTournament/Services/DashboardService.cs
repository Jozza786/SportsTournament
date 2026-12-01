using SportsTournament.Dtos;
using SportsTournament.Repositories;

namespace SportsTournament.Services;

/// <summary>
/// Q4 + Q5: composes the dashboard statistics from repository queries. The
/// grouping/aggregation LINQ queries themselves live in the repositories and
/// run against the EF Core DbSets.
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly ITournamentRepository _tournamentRepo;
    private readonly ITeamRepository _teamRepo;
    private readonly IPlayerRepository _playerRepo;
    private readonly IMatchRepository _matchRepo;

    public DashboardService(ITournamentRepository tournamentRepo, ITeamRepository teamRepo,
        IPlayerRepository playerRepo, IMatchRepository matchRepo)
    {
        _tournamentRepo = tournamentRepo;
        _teamRepo = teamRepo;
        _playerRepo = playerRepo;
        _matchRepo = matchRepo;
    }

    public async Task<DashboardStats> GetStatsAsync()
    {
        var stats = new DashboardStats
        {
            // Q4 (aggregation): Count queries for the statistic cards
            TournamentCount = await _tournamentRepo.CountAsync(),
            TeamCount = await _teamRepo.CountAsync(),
            PlayerCount = await _playerRepo.CountAsync(),
            MatchCount = await _matchRepo.CountAsync()
        };

        // Q4 (GROUPING, query syntax): matches grouped by status -> chips
        var statusCounts = await _matchRepo.GetStatusCountsAsync();
        stats.CompletedMatchCount = statusCounts.TryGetValue("Completed", out var completed) ? completed : 0;
        stats.StatusCounts = statusCounts
            .Select(kvp => new StatusCount(kvp.Key, kvp.Value))
            .OrderBy(s => s.Status)
            .ToList();

        // Q4 (GROUPING, query syntax): teams per tournament and completed
        // (played) matches per tournament, merged into the overview table.
        var teamsPerTournament = await _tournamentRepo.GetTeamCountsPerTournamentAsync();
        var playedPerTournament = await _matchRepo.GetPlayedCountsPerTournamentAsync();

        var tournaments = await _tournamentRepo.GetAllOrderedAsync();
        stats.TournamentOverview = tournaments
            .Select(t => new TournamentOverviewRow(
                t.TournamentId, t.Title, t.Sport, t.Status, t.StartDate, t.EndDate,
                teamsPerTournament.GetValueOrDefault(t.TournamentId),
                playedPerTournament.GetValueOrDefault(t.TournamentId)))
            .ToList();

        // Q4 (sorting + Take): latest results and next fixtures
        stats.RecentResults = await _matchRepo.GetRecentResultsAsync(5);
        stats.UpcomingFixtures = await _matchRepo.GetUpcomingAsync(5);

        return stats;
    }
}
