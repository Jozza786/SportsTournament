using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Services;

/// <summary>
/// Q5 (SRP + DIP): team business logic (duplicate names, delete validation,
/// squad lookups). Depends only on repository abstractions.
/// </summary>
public interface ITeamService
{
    Task<List<TeamListItem>> GetTeamsAsync(string? search = null, int? tournamentId = null);
    Task<Team?> GetTeamAsync(int id);
    Task<List<TeamOption>> GetTeamOptionsAsync(int? tournamentId = null);
    Task<List<PlayerListItem>> GetSquadAsync(int teamId);
    Task<List<MatchListItem>> GetTeamMatchesAsync(int teamId);
    Task<OperationResult> AddTeamAsync(Team team);
    Task<OperationResult> UpdateTeamAsync(Team team);
    Task<OperationResult> DeleteTeamAsync(int id);
}
