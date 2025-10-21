using Microsoft.AspNetCore.Identity;

namespace CargoFlow.Models;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? ProfileImageUrl { get; set; }
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    
    // Driver specific
    public string? VehicleType { get; set; }
    public string? VehicleNumber { get; set; }
    public string? LicenseNumber { get; set; }
    public double? VehicleCapacity { get; set; } // in kg
    public bool IsAvailable { get; set; } = true;
    public double Rating { get; set; } = 5.0;
    public int TotalTrips { get; set; } = 0;
    
    // Navigation properties
    public virtual ICollection<Booking> CustomerBookings { get; set; } = new List<Booking>();
    public virtual ICollection<Booking> DriverBookings { get; set; } = new List<Booking>();
    public virtual ICollection<Review> ReviewsGiven { get; set; } = new List<Review>();
    public virtual ICollection<Review> ReviewsReceived { get; set; } = new List<Review>();
}

public enum UserRole
{
    Customer,
    Driver,
    Admin
}
