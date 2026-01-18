using CreatorDealTracker.Domain.Common;
using CreatorDealTracker.Domain.Enums;

namespace CreatorDealTracker.Domain.Entities;

public class Deliverable : BaseEntity
{
    public Guid DealId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DueDate { get; set; }
    public DeliverableStatus Status { get; set; }
    public string? SubmittedUrl { get; set; }
    public DateTime? SubmittedDate { get; set; }
    public string? FeedbackNotes { get; set; }
    
    // Navigation
    public Deal Deal { get; set; } = null!;
}