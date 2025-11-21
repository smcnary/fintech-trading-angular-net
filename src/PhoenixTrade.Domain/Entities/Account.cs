namespace PhoenixTrade.Domain.Entities;

public class Account
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string BaseCurrency { get; set; } = "USD";
    public AccountStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public ICollection<Balance> Balances { get; set; } = new List<Balance>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<RiskLimit> RiskLimits { get; set; } = new List<RiskLimit>();
}

public enum AccountStatus
{
    Active,
    Suspended,
    Closed
}

