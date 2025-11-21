namespace PhoenixTrade.Domain.Entities;

public class Customer
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? Country { get; set; }
    public KycStatus KycStatus { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}

public enum KycStatus
{
    Pending,
    Approved,
    Rejected
}

