using SportsTournament.Dtos;

namespace SportsTournament.Services;

/// <summary>
/// Q5 (SRP + DIP): dashboard statistics for the home page. The Razor
/// component only calls this interface.
/// </summary>
public interface IDashboardService
{
    Task<DashboardStats> GetStatsAsync();
}
