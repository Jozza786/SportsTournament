using SportsTournament.Data;
using SportsTournament.Dtos;
using SportsTournament.Repositories;

namespace SportsTournament.Services;

/// <summary>
/// Q5 (SRP + DIP): team business rules. Constructor-injected repository
/// abstractions keep data access out of this class and business rules out of
/// the Razor components.
/// </summary>
public class TeamService : ITeamService
{
    private readonly ITeamRepository _teamRepo;
    private readonly ITournamentRepository _tournamentRepo;
    private readonly IMatchRepository _matchRepo;
    private readonly IPlayerRepository _playerRepo;

    // Q5 (DIP): dependencies are injected as ABSTRACTIONS via the constructor.
    public TeamService(ITeamRepository teamRepo, ITournamentRepository tournamentRepo,
        IMatchRepository matchRepo, IPlayerRepository playerRepo)
    {
        _teamRepo = teamRepo;
        _tournamentRepo = tournamentRepo;
        _matchRepo = matchRepo;
        _playerRepo = playerRepo;
    }

    // Q4 (method syntax Where + Select) happens inside TeamRepository.SearchAsync.
    public async Task<List<TeamListItem>> GetTeamsAsync(string? search = null, int? tournamentId = null)
        => await _teamRepo.SearchAsync(search, tournamentId);

    public async Task<Team?> GetTeamAsync(int id)
        => await _teamRepo.GetWithTournamentAsync(id);

    public async Task<List<TeamOption>> GetTeamOptionsAsync(int? tournamentId = null)
        => await _teamRepo.GetOptionsAsync(tournamentId);

    // The squad lookup also goes through a repository abstraction.
    public async Task<List<PlayerListItem>> GetSquadAsync(int teamId)
        => await _playerRepo.SearchAsync(null, teamId);

    public async Task<List<MatchListItem>> GetTeamMatchesAsync(int teamId)
        => await _matchRepo.GetByTeamAsync(teamId);

    public async Task<OperationResult> AddTeamAsync(Team team)
    {
        var ruleError = await ValidateAsync(team, excludeTeamId: null);
        if (ruleError is not null)
        {
            return OperationResult.Fail(ruleError);
        }

        await _teamRepo.AddAsync(team);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateTeamAsync(Team team)
    {
        var existing = await _teamRepo.GetByIdAsync(team.TeamId);
        if (existing is null)
        {
            return OperationResult.Fail("Team not found. It may have been deleted.");
        }

        var ruleError = await ValidateAsync(team, excludeTeamId: team.TeamId);
        if (ruleError is not null)
        {
            return OperationResult.Fail(ruleError);
        }

        await _teamRepo.UpdateAsync(team);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteTeamAsync(int id)
    {
        var existing = await _teamRepo.GetByIdAsync(id);
        if (existing is null)
        {
            return OperationResult.Fail("Team not found. It may have been deleted already.");
        }

        // Delete validation: a team with fixtures is protected by the
        // Restrict delete behaviour configured in the DbContext.
        if (await _teamRepo.HasMatchesAsync(id))
        {
            return OperationResult.Fail(
                $"'{existing.Name}' still has scheduled or completed matches. Delete its matches first.");
        }

        await _teamRepo.DeleteAsync(existing);   // players are removed by cascade
        return OperationResult.Ok();
    }

    /// <summary>Business rules shared by Add and Update (SRP: one helper).</summary>
    private async Task<string?> ValidateAsync(Team team, int? excludeTeamId)
    {
        if (string.IsNullOrWhiteSpace(team.Name))
        {
            return "Team name is required.";
        }

        if (!await _tournamentRepo.ExistsAsync(team.TournamentId))
        {
            return "The selected tournament does not exist.";
        }

        if (await _teamRepo.NameExistsAsync(team.TournamentId, team.Name, excludeTeamId))
        {
            return $"A team named '{team.Name}' is already registered in this tournament.";
        }

        return null;
    }
}
