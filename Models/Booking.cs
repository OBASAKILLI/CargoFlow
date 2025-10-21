using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoFlow.Models;

public class Booking
{
    [Key]
    public int Id { get; set; }
    
    public string BookingNumber { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
    
    // Customer Information
    public string CustomerId { get; set; } = string.Empty;
    [ForeignKey("CustomerId")]
    public virtual ApplicationUser? Customer { get; set; }
    
    // Driver Information
    public string? DriverId { get; set; }
    [ForeignKey("DriverId")]
    public virtual ApplicationUser? Driver { get; set; }
    
    // Pickup Details
    public string PickupAddress { get; set; } = string.Empty;
    public double PickupLatitude { get; set; }
    public double PickupLongitude { get; set; }
    public DateTime PickupDateTime { get; set; }
    public string? PickupContactName { get; set; }
    public string? PickupContactPhone { get; set; }
    
    // Delivery Details
    public string DeliveryAddress { get; set; } = string.Empty;
    public double DeliveryLatitude { get; set; }
    public double DeliveryLongitude { get; set; }
    public DateTime? DeliveryDateTime { get; set; }
    public string? DeliveryContactName { get; set; }
    public string? DeliveryContactPhone { get; set; }
    
    // Cargo Details
    public string CargoDescription { get; set; } = string.Empty;
    public double Weight { get; set; } // in kg
    public string? Dimensions { get; set; } // LxWxH
    public CargoType CargoType { get; set; }
    public bool IsFragile { get; set; }
    public bool RequiresRefrigeration { get; set; }
    public string? SpecialInstructions { get; set; }
    
    // Pricing
    public decimal EstimatedPrice { get; set; }
    public decimal? FinalPrice { get; set; }
    public decimal Distance { get; set; } // in km
    
    // Status
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AcceptedAt { get; set; }
    public DateTime? PickedUpAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    
    // Tracking
    public string? TrackingCode { get; set; }
    public virtual ICollection<LocationUpdate> LocationUpdates { get; set; } = new List<LocationUpdate>();
    
    // Payment
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public string? PaymentIntentId { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    
    // Review
    public virtual Review? Review { get; set; }
}

public enum BookingStatus
{
    Pending,
    Searching,
    Accepted,
    DriverEnRoute,
    Arrived,
    PickedUp,
    InTransit,
    Delivered,
    Cancelled,
    Failed
}

public enum CargoType
{
    Documents,
    Electronics,
    Furniture,
    Food,
    Clothing,
    Industrial,
    Medical,
    Other
}

public enum PaymentStatus
{
    Pending,
    Processing,
    Completed,
    Failed,
    Refunded
}

public enum PaymentMethod
{
    CreditCard,
    DebitCard,
    Cash,
    Wallet
}
