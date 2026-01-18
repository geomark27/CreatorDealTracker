using CreatorDealTracker.Domain.Common;

namespace CreatorDealTracker.Domain.Entities;

public class Creator : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public int FollowersCount { get; set; }
    public string? Niche { get; set; }
    
    // Navigation
    public ICollection<Deal> Deals { get; set; } = new List<Deal>();
}