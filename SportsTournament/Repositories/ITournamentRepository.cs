using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Repositories;

/// <summary>
/// Q5 (ISP): focused data-access contract for tournaments only.
/// </summary>
public interface ITournamentRepository : IGenericRepository<Tournament>
{
    Task<List<Tournament>> GetAllOrderedAsync();
    Task<bool> TitleExistsAsync(string title, int? excludeTournamentId);
    Task<int> CountAsync();

    /// <summary>Q4 (grouping): number of registered teams per tournament.</summary>
    Task<Dictionary<int, int>> GetTeamCountsPerTournamentAsync();
}
