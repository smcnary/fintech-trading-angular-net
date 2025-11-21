namespace PhoenixTrade.Domain.Entities;

public class Balance
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal Available { get; set; }
    public decimal Locked { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public Account Account { get; set; } = null!;
}

