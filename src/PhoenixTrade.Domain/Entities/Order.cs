namespace PhoenixTrade.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }
    public string? ExternalOrderId { get; set; }
    public Guid AccountId { get; set; }
    public Guid InstrumentId { get; set; }
    public OrderSide Side { get; set; }
    public OrderType Type { get; set; }
    public decimal? Price { get; set; }
    public decimal Quantity { get; set; }
    public decimal FilledQuantity { get; set; }
    public OrderStatus Status { get; set; }
    public TimeInForce TimeInForce { get; set; }
    public string? RejectReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string Metadata { get; set; } = "{}"; // JSONB stored as string
    
    // Navigation properties
    public Account Account { get; set; } = null!;
    public Instrument Instrument { get; set; } = null!;
    public ICollection<Trade> Trades { get; set; } = new List<Trade>();
}

public enum OrderSide
{
    Buy,
    Sell
}

public enum OrderType
{
    Market,
    Limit,
    Stop,
    StopLimit
}

public enum OrderStatus
{
    New,
    PartiallyFilled,
    Filled,
    Cancelled,
    Rejected
}

public enum TimeInForce
{
    Day,
    IOC, // Immediate or Cancel
    FOK, // Fill or Kill
    GTC  // Good Till Cancel
}

