using Microsoft.EntityFrameworkCore;
using SportsTournament.Data;
using SportsTournament.Dtos;
using SportsTournament.Repositories;

namespace SportsTournament.Services;

/// <summary>
/// Q5 (SRP + DIP): business rules for tournaments live here - duplicate
/// titles, date-range checks - and the class depends only on the repository
/// abstraction (constructor injection), never on DbContext or UI code.
/// </summary>
public class TournamentService : ITournamentService
{
    private readonly ITournamentRepository _tournamentRepo;

    public TournamentService(ITournamentRepository tournamentRepo)
    {
        _tournamentRepo = tournamentRepo;
    }

    public async Task<List<Tournament>> GetTournamentsAsync()
        => await _tournamentRepo.GetAllOrderedAsync();

    public async Task<Tournament?> GetTournamentAsync(int id)
        => await _tournamentRepo.GetByIdAsync(id);

    public async Task<List<TournamentOption>> GetOptionsAsync()
    {
        var tournaments = await _tournamentRepo.GetAllOrderedAsync();
        return tournaments
            .Select(t => new TournamentOption(t.TournamentId, $"{t.Title} ({t.Sport})"))
            .ToList();
    }

    public async Task<OperationResult> AddTournamentAsync(Tournament tournament)
    {
        var ruleError = Validate(tournament);
        if (ruleError is not null)
        {
            return OperationResult.Fail(ruleError);
        }

        if (await _tournamentRepo.TitleExistsAsync(tournament.Title, null))
        {
            return OperationResult.Fail($"A tournament named '{tournament.Title}' already exists.");
        }

        await _tournamentRepo.AddAsync(tournament);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateTournamentAsync(Tournament tournament)
    {
        var existing = await _tournamentRepo.GetByIdAsync(tournament.TournamentId);
        if (existing is null)
        {
            return OperationResult.Fail("Tournament not found. It may have been deleted.");
        }

        var ruleError = Validate(tournament);
        if (ruleError is not null)
        {
            return OperationResult.Fail(ruleError);
        }

        if (await _tournamentRepo.TitleExistsAsync(tournament.Title, tournament.TournamentId))
        {
            return OperationResult.Fail($"Another tournament named '{tournament.Title}' already exists.");
        }

        await _tournamentRepo.UpdateAsync(tournament);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteTournamentAsync(int id)
    {
        var existing = await _tournamentRepo.GetByIdAsync(id);
        if (existing is null)
        {
            return OperationResult.Fail("Tournament not found. It may have been deleted already.");
        }

        try
        {
            // Cascade removes the tournament's teams, players and matches
            // (DeleteBehavior.Cascade configured in ApplicationDbContext).
            await _tournamentRepo.DeleteAsync(existing);
            return OperationResult.Ok();
        }
        catch (DbUpdateException)
        {
            return OperationResult.Fail("The tournament could not be deleted because of database constraints.");
        }
    }

    /// <summary>Business rule shared by Add and Update (SRP: one private helper).</summary>
    private static string? Validate(Tournament tournament)
    {
        if (string.IsNullOrWhiteSpace(tournament.Title))
        {
            return "Tournament title is required.";
        }

        if (tournament.EndDate.Date < tournament.StartDate.Date)
        {
            return "End date must be on or after the start date.";
        }

        return null;
    }
}
