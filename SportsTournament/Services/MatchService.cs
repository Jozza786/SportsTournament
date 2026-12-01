using Microsoft.EntityFrameworkCore;
using SportsTournament.Data;
using SportsTournament.Dtos;
using SportsTournament.Repositories;

namespace SportsTournament.Services;

/// <summary>
/// Q5 (SRP + DIP): match business rules. All persistence goes through
/// repository abstractions; this class never touches DbContext or UI.
/// </summary>
public class MatchService : IMatchService
{
    private readonly IMatchRepository _matchRepo;
    private readonly ITeamRepository _teamRepo;
    private readonly ITournamentRepository _tournamentRepo;

    public MatchService(IMatchRepository matchRepo, ITeamRepository teamRepo, ITournamentRepository tournamentRepo)
    {
        _matchRepo = matchRepo;
        _teamRepo = teamRepo;
        _tournamentRepo = tournamentRepo;
    }

    // Q4 (sorting + paging + filtering) happens inside MatchRepository.
    public async Task<List<MatchListItem>> GetFixturesAsync(MatchFilter filter)
        => await _matchRepo.GetFixturesAsync(filter);

    public async Task<int> CountFixturesAsync(MatchFilter filter)
        => await _matchRepo.CountFixturesAsync(filter);

    public async Task<Match?> GetMatchAsync(int id)
        => await _matchRepo.GetWithTeamsAsync(id);

    public async Task<List<Match>> GetScheduledMatchesAsync(int? tournamentId)
        => await _matchRepo.GetScheduledAsync(tournamentId);

    public async Task<OperationResult> AddMatchAsync(Match match)
    {
        var ruleError = await ValidateAsync(match);
        if (ruleError is not null)
        {
            return OperationResult.Fail(ruleError);
        }

        match.Status = "Scheduled";
        match.HomeScore = null;
        match.AwayScore = null;
        await _matchRepo.AddAsync(match);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateMatchAsync(Match match)
    {
        var existing = await _matchRepo.GetByIdAsync(match.MatchId);
        if (existing is null)
        {
            return OperationResult.Fail("Match not found. It may have been deleted.");
        }

        var ruleError = await ValidateAsync(match);
        if (ruleError is not null)
        {
            return OperationResult.Fail(ruleError);
        }

        await _matchRepo.UpdateAsync(match);
        return OperationResult.Ok();
    }

    /// <summary>
    /// Q4 (lookup with FirstOrDefault): records the score of one match and
    /// flips its status to Completed so it feeds the points table.
    /// </summary>
    public async Task<OperationResult> SaveResultAsync(int matchId, int? homeScore, int? awayScore)
    {
        var match = await _matchRepo.GetWithTeamsAsync(matchId);
        if (match is null)
        {
            return OperationResult.Fail("Match not found. It may have been deleted.");
        }

        if (homeScore is null || awayScore is null)
        {
            return OperationResult.Fail("Both home and away scores are required.");
        }

        if (homeScore < 0 || awayScore < 0 || homeScore > 500 || awayScore > 500)
        {
            return OperationResult.Fail("Scores must be between 0 and 500.");
        }

        match.HomeScore = homeScore;
        match.AwayScore = awayScore;
        match.Status = "Completed";

        await _matchRepo.UpdateAsync(match);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteMatchAsync(int id)
    {
        var existing = await _matchRepo.GetByIdAsync(id);
        if (existing is null)
        {
            return OperationResult.Fail("Match not found. It may have been deleted already.");
        }

        await _matchRepo.DeleteAsync(existing);
        return OperationResult.Ok();
    }

    private async Task<string?> ValidateAsync(Match match)
    {
        if (match.HomeTeamId == match.AwayTeamId)
        {
            return "The home team and the away team must be different.";
        }

        var tournament = await _tournamentRepo.GetByIdAsync(match.TournamentId);
        if (tournament is null)
        {
            return "The selected tournament does not exist.";
        }

        // Both teams must be registered in the same tournament (business rule).
        if (!await _teamRepo.ExistsInTournamentAsync(match.HomeTeamId, match.TournamentId))
        {
            return "The home team is not registered in the selected tournament.";
        }

        if (!await _teamRepo.ExistsInTournamentAsync(match.AwayTeamId, match.TournamentId))
        {
            return "The away team is not registered in the selected tournament.";
        }

        // Fixtures must be inside the tournament window (business rule).
        if (match.MatchDateTime.Date < tournament.StartDate.Date
            || match.MatchDateTime.Date > tournament.EndDate.Date)
        {
            return $"Match date must be between {tournament.StartDate:dd MMM yyyy} and {tournament.EndDate:dd MMM yyyy}.";
        }

        return null;
    }
}
