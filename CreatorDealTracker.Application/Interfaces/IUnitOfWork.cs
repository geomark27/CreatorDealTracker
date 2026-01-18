using CreatorDealTracker.Domain.Entities;

namespace CreatorDealTracker.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Creator> Creators { get; }
    IRepository<Deal> Deals { get; }
    IRepository<Deliverable> Deliverables { get; }
    IRepository<Payment> Payments { get; }
    
    Task<int> SaveChangesAsync();
}