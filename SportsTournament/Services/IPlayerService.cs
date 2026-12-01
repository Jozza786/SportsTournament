using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Services;

/// <summary>
/// Q5 (SRP + DIP): player business logic (jersey uniqueness, team checks).
/// Depends only on repository abstractions.
/// </summary>
public interface IPlayerService
{
    Task<List<PlayerListItem>> GetPlayersAsync(string? search = null, int? teamId = null);
    Task<Player?> GetPlayerAsync(int id);
    Task<OperationResult> AddPlayerAsync(Player player);
    Task<OperationResult> UpdatePlayerAsync(Player player);
    Task<OperationResult> DeletePlayerAsync(int id);
}
