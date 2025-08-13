using FinancialTracker.Application.Abstractions.Repositories;
using FinancialTracker.Infrastructure.Persistence;

namespace FinancialTracker.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    public UnitOfWork(AppDbContext db) => _db = db;
    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
