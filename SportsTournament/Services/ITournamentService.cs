using SportsTournament.Data;
using SportsTournament.Dtos;

namespace SportsTournament.Services;

/// <summary>
/// Q5 (SRP + DIP): tournament business logic. The UI calls this interface;
/// the implementation depends on ITournamentRepository (an abstraction), so
/// the UI never contains persistence code and the service never contains UI.
/// </summary>
public interface ITournamentService
{
    Task<List<Tournament>> GetTournamentsAsync();
    Task<Tournament?> GetTournamentAsync(int id);
    Task<List<TournamentOption>> GetOptionsAsync();
    Task<OperationResult> AddTournamentAsync(Tournament tournament);
    Task<OperationResult> UpdateTournamentAsync(Tournament tournament);
    Task<OperationResult> DeleteTournamentAsync(int id);
}
