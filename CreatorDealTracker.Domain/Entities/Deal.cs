using CreatorDealTracker.Domain.Common;
using CreatorDealTracker.Domain.Enums;

namespace CreatorDealTracker.Domain.Entities;

public class Deal : BaseEntity
{
    public Guid CreatorId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string? BrandContactEmail { get; set; }
    public decimal TotalAmount { get; set; }
    public DealStatus Status { get; set; }
    public DateTime? SignedDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Notes { get; set; }
    
    // Navigation
    public Creator Creator { get; set; } = null!;
    public ICollection<Deliverable> Deliverables { get; set; } = new List<Deliverable>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}