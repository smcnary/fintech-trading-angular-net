namespace PhoenixTrade.Domain.Entities;

public class AuditLog
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string ActionType { get; set; } = string.Empty; // Login, PlaceOrder, UpdateProfile, etc.
    public string EntityType { get; set; } = string.Empty; // Order, Account, User, etc.
    public Guid? EntityId { get; set; }
    public string Details { get; set; } = "{}"; // JSONB stored as string
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public User? User { get; set; }
}

