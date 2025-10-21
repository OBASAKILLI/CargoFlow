using CargoFlow.Data;
using CargoFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Services;

public class DriverService : IDriverService
{
    private readonly ApplicationDbContext _context;

    public DriverService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ApplicationUser>> GetAvailableDriversAsync(double latitude, double longitude, double radiusKm = 10)
    {
        var drivers = await _context.Users
            .Where(u => u.Role == UserRole.Driver && 
                       u.IsAvailable && 
                       u.IsActive &&
                       u.Latitude != null && 
                       u.Longitude != null)
            .ToListAsync();

        // Filter by distance (simple approximation)
        var nearbyDrivers = drivers
            .Where(d => CalculateDistance(latitude, longitude, d.Latitude!.Value, d.Longitude!.Value) <= radiusKm)
            .OrderBy(d => d.Rating)
            .ToList();

        return nearbyDrivers;
    }

    public async Task<bool> UpdateDriverLocationAsync(string driverId, double latitude, double longitude)
    {
        var driver = await _context.Users.FindAsync(driverId);
        if (driver == null || driver.Role != UserRole.Driver)
            return false;

        driver.Latitude = latitude;
        driver.Longitude = longitude;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateDriverAvailabilityAsync(string driverId, bool isAvailable)
    {
        var driver = await _context.Users.FindAsync(driverId);
        if (driver == null || driver.Role != UserRole.Driver)
            return false;

        driver.IsAvailable = isAvailable;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<ApplicationUser?> GetDriverDetailsAsync(string driverId)
    {
        return await _context.Users
            .Include(u => u.ReviewsReceived)
            .FirstOrDefaultAsync(u => u.Id == driverId && u.Role == UserRole.Driver);
    }

    public async Task<Dictionary<string, object>> GetDriverStatisticsAsync(string driverId)
    {
        var driver = await _context.Users.FindAsync(driverId);
        if (driver == null)
            return new Dictionary<string, object>();

        var completedBookings = await _context.Bookings
            .Where(b => b.DriverId == driverId && b.Status == BookingStatus.Delivered)
            .ToListAsync();

        var stats = new Dictionary<string, object>
        {
            ["TotalTrips"] = driver.TotalTrips,
            ["Rating"] = driver.Rating,
            ["CompletedThisMonth"] = completedBookings.Count(b => b.DeliveredAt >= DateTime.UtcNow.AddMonths(-1)),
            ["TotalEarnings"] = completedBookings.Sum(b => b.FinalPrice ?? b.EstimatedPrice),
            ["IsAvailable"] = driver.IsAvailable,
            ["VehicleType"] = driver.VehicleType ?? "N/A"
        };

        return stats;
    }

    public async Task<bool> UpdateDriverRatingAsync(string driverId, int newRating)
    {
        var driver = await _context.Users.FindAsync(driverId);
        if (driver == null || driver.Role != UserRole.Driver)
            return false;

        var reviews = await _context.Reviews
            .Where(r => r.ReviewedUserId == driverId)
            .ToListAsync();

        if (reviews.Any())
        {
            driver.Rating = reviews.Average(r => r.Rating);
        }

        await _context.SaveChangesAsync();
        return true;
    }

    private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        // Haversine formula
        var R = 6371; // Earth's radius in km
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }
}
