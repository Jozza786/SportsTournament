using Microsoft.EntityFrameworkCore;
using SportsTournament.Data;

namespace SportsTournament.Repositories;

/// <summary>
/// Q5 (SRP + OCP): generic EF Core repository. Every method creates a
/// short-lived DbContext from the factory (the recommended pattern for Blazor
/// Server) and contains persistence code only. Derived repositories
/// (TeamRepository, MatchRepository, ...) extend this class with focused
/// queries instead of modifying it (open/closed principle).
/// </summary>
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly IDbContextFactory<ApplicationDbContext> _factory;

    public GenericRepository(IDbContextFactory<ApplicationDbContext> factory)
    {
        _factory = factory;
    }

    public virtual async Task<List<T>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Set<T>().AsNoTracking().ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Set<T>().FindAsync(id);
    }

    public virtual async Task<bool> ExistsAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Set<T>().FindAsync(id) is not null;
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Set<T>().Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Set<T>().Update(entity);
        await db.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(T entity)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Set<T>().Remove(entity);
        await db.SaveChangesAsync();
    }
}
