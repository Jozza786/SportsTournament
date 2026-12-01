using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Services;

/// <summary>
/// Q5 (SRP + DIP): match/fixture business logic (same-tournament teams, dates
/// inside the tournament window, result recording).
/// </summary>
public interface IMatchService
{
    Task<List<MatchListItem>> GetFixturesAsync(MatchFilter filter);
    Task<int> CountFixturesAsync(MatchFilter filter);
    Task<Match?> GetMatchAsync(int id);
    Task<List<Match>> GetScheduledMatchesAsync(int? tournamentId);
    Task<OperationResult> AddMatchAsync(Match match);
    Task<OperationResult> UpdateMatchAsync(Match match);
    Task<OperationResult> SaveResultAsync(int matchId, int? homeScore, int? awayScore);
    Task<OperationResult> DeleteMatchAsync(int id);
}
