using SportsTournament.Data;
using SportsTournament.Dtos;
using SportsTournament.Repositories;

namespace SportsTournament.Services;

/// <summary>
/// Q5 (SRP + DIP): player business rules, including the jersey-number
/// uniqueness check performed with a LINQ Any query (Q4).
/// </summary>
public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _playerRepo;
    private readonly ITeamRepository _teamRepo;

    public PlayerService(IPlayerRepository playerRepo, ITeamRepository teamRepo)
    {
        _playerRepo = playerRepo;
        _teamRepo = teamRepo;
    }

    public async Task<List<PlayerListItem>> GetPlayersAsync(string? search = null, int? teamId = null)
        => await _playerRepo.SearchAsync(search, teamId);

    public async Task<Player?> GetPlayerAsync(int id)
        => await _playerRepo.GetByIdAsync(id);

    public async Task<OperationResult> AddPlayerAsync(Player player)
    {
        var ruleError = await ValidateAsync(player, excludePlayerId: null);
        if (ruleError is not null)
        {
            return OperationResult.Fail(ruleError);
        }

        await _playerRepo.AddAsync(player);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdatePlayerAsync(Player player)
    {
        var existing = await _playerRepo.GetByIdAsync(player.PlayerId);
        if (existing is null)
        {
            return OperationResult.Fail("Player not found. The record may have been deleted.");
        }

        var ruleError = await ValidateAsync(player, excludePlayerId: player.PlayerId);
        if (ruleError is not null)
        {
            return OperationResult.Fail(ruleError);
        }

        await _playerRepo.UpdateAsync(player);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeletePlayerAsync(int id)
    {
        var existing = await _playerRepo.GetByIdAsync(id);
        if (existing is null)
        {
            return OperationResult.Fail("Player not found. The record may have been deleted already.");
        }

        await _playerRepo.DeleteAsync(existing);
        return OperationResult.Ok();
    }

    private async Task<string?> ValidateAsync(Player player, int? excludePlayerId)
    {
        if (string.IsNullOrWhiteSpace(player.FullName))
        {
            return "Player name is required.";
        }

        if (player.JerseyNumber is < 1 or > 99)
        {
            return "Jersey number must be between 1 and 99.";
        }

        if (!await _teamRepo.ExistsAsync(player.TeamId))
        {
            return "The selected team does not exist.";
        }

        // Q4 (quantifier): Any - jersey number must be unique inside the team.
        if (await _playerRepo.JerseyNumberExistsAsync(player.TeamId, player.JerseyNumber, excludePlayerId))
        {
            return $"Jersey number {player.JerseyNumber} is already taken in this team.";
        }

        return null;
    }
}
