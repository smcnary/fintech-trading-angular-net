namespace PhoenixTrade.Domain.Entities;

public class Trade
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string? ExternalTradeId { get; set; }
    public Guid InstrumentId { get; set; }
    public Guid AccountId { get; set; }
    public OrderSide Side { get; set; }
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
    public DateTime TradeTime { get; set; }
    
    // Navigation properties
    public Order Order { get; set; } = null!;
    public Instrument Instrument { get; set; } = null!;
    public Account Account { get; set; } = null!;
}

