using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Repositories;

/// <summary>
/// Q5 (ISP): focused data-access contract for teams only.
/// </summary>
public interface ITeamRepository : IGenericRepository<Team>
{
    /// <summary>Q4 (query syntax): teams registered in one selected tournament.</summary>
    Task<List<Team>> GetByTournamentAsync(int tournamentId);

    /// <summary>Q4 (method syntax Where + Select): search / filter teams.</summary>
    Task<List<TeamListItem>> SearchAsync(string? searchTerm, int? tournamentId);

    Task<Team?> GetWithTournamentAsync(int teamId);
    Task<List<TeamOption>> GetOptionsAsync(int? tournamentId);
    Task<bool> NameExistsAsync(int tournamentId, string name, int? excludeTeamId);
    Task<bool> ExistsInTournamentAsync(int teamId, int tournamentId);
    Task<bool> HasMatchesAsync(int teamId);
    Task<int> CountAsync();
}
