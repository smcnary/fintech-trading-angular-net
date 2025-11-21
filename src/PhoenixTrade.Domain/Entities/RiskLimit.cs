namespace PhoenixTrade.Domain.Entities;

public class RiskLimit
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public Guid? InstrumentId { get; set; }
    public decimal? MaxNotional { get; set; }
    public decimal? MaxPositionSize { get; set; }
    public decimal? MaxDailyVolume { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public Account Account { get; set; } = null!;
    public Instrument? Instrument { get; set; }
}

