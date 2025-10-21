using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoFlow.Models;

public class Notification
{
    [Key]
    public int Id { get; set; }
    
    public string UserId { get; set; } = string.Empty;
    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }
    
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? RelatedEntityId { get; set; }
}

public enum NotificationType
{
    BookingCreated,
    BookingAccepted,
    DriverArrived,
    CargoPickedUp,
    CargoDelivered,
    BookingCancelled,
    PaymentReceived,
    NewMessage,
    SystemAlert
}
