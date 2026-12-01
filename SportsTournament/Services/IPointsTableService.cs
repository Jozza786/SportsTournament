using SportsTournament.Dtos;

namespace SportsTournament.Services;

/// <summary>
/// Q5 (SRP + DIP): points-table business logic. Depends on repository
/// abstractions and on IScoringRule (the scoring rule is injected, so a new
/// points system can replace it without touching this class - OCP/LSP).
/// </summary>
public interface IPointsTableService
{
    /// <summary>Computes the points table of one tournament from completed matches.</summary>
    Task<List<PointsRow>> GetTableAsync(int tournamentId);
}
