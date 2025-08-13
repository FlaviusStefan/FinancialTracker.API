using System.Linq.Expressions;
using FinancialTracker.Application.Abstractions.Repositories;
using FinancialTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinancialTracker.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _set;

    public GenericRepository(AppDbContext db)
    {
        _db = db;
        _set = _db.Set<T>();
    }

    public async Task<T> AddAsync(T entity)
    {
        await _set.AddAsync(entity);
        return entity;
    }

    public Task AddRangeAsync(IEnumerable<T> entities) => _set.AddRangeAsync(entities);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity); // soft delete is handled in AppDbContext

    public async Task<T?> GetByIdAsync(Guid id) => await _set.FindAsync(id);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) => _set.AnyAsync(predicate);

    public async Task<IReadOnlyList<T>> ListAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        string? includeString = null,
        int? skip = null,
        int? take = null)
    {
        IQueryable<T> q = _set.AsQueryable();
        if (predicate != null) q = q.Where(predicate);
        if (!string.IsNullOrWhiteSpace(includeString)) q = q.Include(includeString);
        if (orderBy != null) q = orderBy(q);
        if (skip.HasValue) q = q.Skip(skip.Value);
        if (take.HasValue) q = q.Take(take.Value);
        return await q.AsNoTracking().ToListAsync();
    }

    public async Task<IReadOnlyList<T>> ListAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        List<Expression<Func<T, object>>>? includes = null,
        int? skip = null,
        int? take = null)
    {
        IQueryable<T> q = _set.AsQueryable();
        if (predicate != null) q = q.Where(predicate);
        if (includes != null) q = includes.Aggregate(q, (current, include) => current.Include(include));
        if (orderBy != null) q = orderBy(q);
        if (skip.HasValue) q = q.Skip(skip.Value);
        if (take.HasValue) q = q.Take(take.Value);
        return await q.AsNoTracking().ToListAsync();
    }
}
