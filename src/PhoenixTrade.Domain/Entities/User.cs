using Microsoft.AspNetCore.Identity;

namespace PhoenixTrade.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public UserStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public Customer? Customer { get; set; }
}

public enum UserStatus
{
    Active,
    Locked,
    PendingKyc
}

