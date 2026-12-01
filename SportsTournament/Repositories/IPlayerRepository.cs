using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Repositories;

/// <summary>
/// Q5 (ISP): focused data-access contract for players only.
/// </summary>
public interface IPlayerRepository : IGenericRepository<Player>
{
    /// <summary>Q4 (method syntax Where + Select): search / filter players.</summary>
    Task<List<PlayerListItem>> SearchAsync(string? searchTerm, int? teamId);

    Task<List<Player>> GetByTeamAsync(int teamId);

    /// <summary>Q4 (quantifier Any): jersey number already taken in the team?</summary>
    Task<bool> JerseyNumberExistsAsync(int teamId, int jerseyNumber, int? excludePlayerId);

    Task<int> CountAsync();
}
