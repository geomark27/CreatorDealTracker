using CreatorDealTracker.Domain.Common;
using CreatorDealTracker.Domain.Enums;

namespace CreatorDealTracker.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid DealId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReceivedDate { get; set; }
    public PaymentStatus Status { get; set; }
    public string? PaymentMethod { get; set; }
    public string? TransactionReference { get; set; }
    public string? Notes { get; set; }
    
    // Navigation
    public Deal Deal { get; set; } = null!;
}