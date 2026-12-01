using SportsTournament.Dtos;
using SportsTournament.Repositories;
using SportsTournament.Services.Scoring;

namespace SportsTournament.Services;

/// <summary>
/// Q4 + Q5: the points table is computed entirely with LINQ (aggregation,
/// grouping-style flattening, sorting) and with the injected IScoringRule so
/// the scoring system stays replaceable (OCP/LSP).
///
/// Scoring rule: Win = 3 points, Draw = 1 point, Loss = 0 points.
/// Only matches with Status = "Completed" are counted.
/// </summary>
public class PointsTableService : IPointsTableService
{
    private readonly IMatchRepository _matchRepo;
    private readonly ITeamRepository _teamRepo;
    private readonly IScoringRule _scoringRule;

    public PointsTableService(IMatchRepository matchRepo, ITeamRepository teamRepo, IScoringRule scoringRule)
    {
        _matchRepo = matchRepo;
        _teamRepo = teamRepo;
        _scoringRule = scoringRule;
    }

    public async Task<List<PointsRow>> GetTableAsync(int tournamentId)
    {
        var teams = await _teamRepo.GetByTournamentAsync(tournamentId);
        var matches = await _matchRepo.GetCompletedByTournamentAsync(tournamentId);

        // Q4 (method syntax): flatten every completed match into two entries -
        // one from the home team's perspective and one from the away team's.
        var entries = matches
            .Where(m => m.HomeScore.HasValue && m.AwayScore.HasValue
                        && m.HomeTeam != null && m.AwayTeam != null)
            .SelectMany(m => new[]
            {
                new { TeamId = m.HomeTeamId, TeamName = m.HomeTeam!.Name,
                      Scored = m.HomeScore!.Value, Conceded = m.AwayScore!.Value },
                new { TeamId = m.AwayTeamId, TeamName = m.AwayTeam!.Name,
                      Scored = m.AwayScore!.Value, Conceded = m.HomeScore!.Value }
            });

        // Q4 (GROUPING + AGGREGATION): totals per team.
        var totals = entries
            .GroupBy(e => new { e.TeamId, e.TeamName })
            .Select(g =>
            {
                var row = new PointsRow
                {
                    TeamId = g.Key.TeamId,
                    TeamName = g.Key.TeamName,
                    Played = g.Count(),
                    Won = g.Count(e => _scoringRule.GetOutcome(e.Scored, e.Conceded) == MatchOutcome.Win),
                    Drawn = g.Count(e => _scoringRule.GetOutcome(e.Scored, e.Conceded) == MatchOutcome.Draw),
                    Lost = g.Count(e => _scoringRule.GetOutcome(e.Scored, e.Conceded) == MatchOutcome.Loss),
                    GoalsFor = g.Sum(e => e.Scored),
                    GoalsAgainst = g.Sum(e => e.Conceded)
                };
                row.GoalDifference = row.GoalsFor - row.GoalsAgainst;
                row.Points = row.Won * _scoringRule.PointsForWin
                           + row.Drawn * _scoringRule.PointsForDraw
                           + row.Lost * _scoringRule.PointsForLoss;
                return row;
            })
            .ToList();

        // Teams that have not played yet still appear with zero values
        // (Q4 lookup: FirstOrDefault).
        var table = teams
            .Select(t => totals.FirstOrDefault(r => r.TeamId == t.TeamId)
                         ?? new PointsRow { TeamId = t.TeamId, TeamName = t.Name })
            .OrderByDescending(r => r.Points)
            .ThenByDescending(r => r.GoalDifference)
            .ThenByDescending(r => r.GoalsFor)
            .ThenBy(r => r.TeamName)
            .ToList();

        for (var i = 0; i < table.Count; i++)
        {
            table[i].Position = i + 1;
        }

        return table;
    }
}
