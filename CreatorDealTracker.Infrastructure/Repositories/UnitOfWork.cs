using CreatorDealTracker.Application.Interfaces;
using CreatorDealTracker.Domain.Entities;
using CreatorDealTracker.Infrastructure.Persistence;

namespace CreatorDealTracker.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    
    public IRepository<Creator> Creators { get; }
    public IRepository<Deal> Deals { get; }
    public IRepository<Deliverable> Deliverables { get; }
    public IRepository<Payment> Payments { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Creators = new Repository<Creator>(context);
        Deals = new Repository<Deal>(context);
        Deliverables = new Repository<Deliverable>(context);
        Payments = new Repository<Payment>(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}