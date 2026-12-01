namespace SportsTournament.Repositories;

/// <summary>
/// Q5 (SRP + ISP + OCP): a small, generic data-access contract.
/// - SRP: this interface (and its implementations) contain DATA ACCESS only -
///   no business rules and no UI code.
/// - ISP: the interface is small and focused; entity-specific queries live in
///   dedicated interfaces (ITeamRepository, IMatchRepository, ...).
/// - OCP: because it is generic, a new entity can reuse the contract without
///   modifying existing code.
/// Razor components never use this interface directly - they call services.
/// </summary>
public interface IGenericRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}
