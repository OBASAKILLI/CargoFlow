using CargoFlow.Data;
using CargoFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Services;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _context;
    private readonly INotificationService _notificationService;

    public BookingService(ApplicationDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<Booking> CreateBookingAsync(Booking booking)
    {
        booking.BookingNumber = GenerateBookingNumber();
        booking.TrackingCode = GenerateTrackingCode();
        booking.Status = BookingStatus.Pending;
        booking.CreatedAt = DateTime.UtcNow;

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        await _notificationService.SendNotificationAsync(
            booking.CustomerId,
            "Booking Created",
            $"Your booking {booking.BookingNumber} has been created successfully.",
            NotificationType.BookingCreated,
            booking.Id.ToString()
        );

        return booking;
    }

    public async Task<Booking?> GetBookingByIdAsync(int id)
    {
        return await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Driver)
            .Include(b => b.LocationUpdates)
            .Include(b => b.Review)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Booking?> GetBookingByNumberAsync(string bookingNumber)
    {
        return await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Driver)
            .Include(b => b.LocationUpdates)
            .FirstOrDefaultAsync(b => b.BookingNumber == bookingNumber);
    }

    public async Task<List<Booking>> GetUserBookingsAsync(string userId, UserRole role)
    {
        var query = _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Driver)
            .AsQueryable();

        // If userId is empty, return all bookings (for demo/admin purposes)
        if (!string.IsNullOrEmpty(userId))
        {
            query = role switch
            {
                UserRole.Customer => query.Where(b => b.CustomerId == userId),
                UserRole.Driver => query.Where(b => b.DriverId == userId),
                _ => query
            };
        }

        return await query
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetPendingBookingsAsync()
    {
        return await _context.Bookings
            .Include(b => b.Customer)
            .Where(b => b.Status == BookingStatus.Pending || b.Status == BookingStatus.Searching)
            .OrderBy(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> AcceptBookingAsync(int bookingId, string driverId)
    {
        var booking = await GetBookingByIdAsync(bookingId);
        if (booking == null || booking.Status != BookingStatus.Pending)
            return false;

        booking.DriverId = driverId;
        booking.Status = BookingStatus.Accepted;
        booking.AcceptedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _notificationService.SendNotificationAsync(
            booking.CustomerId,
            "Driver Assigned",
            $"A driver has been assigned to your booking {booking.BookingNumber}.",
            NotificationType.BookingAccepted,
            booking.Id.ToString()
        );

        return true;
    }

    public async Task<bool> UpdateBookingStatusAsync(int bookingId, BookingStatus status)
    {
        var booking = await GetBookingByIdAsync(bookingId);
        if (booking == null)
            return false;

        booking.Status = status;

        switch (status)
        {
            case BookingStatus.PickedUp:
                booking.PickedUpAt = DateTime.UtcNow;
                await _notificationService.SendNotificationAsync(
                    booking.CustomerId,
                    "Cargo Picked Up",
                    $"Your cargo has been picked up. Tracking: {booking.TrackingCode}",
                    NotificationType.CargoPickedUp,
                    booking.Id.ToString()
                );
                break;
            case BookingStatus.Delivered:
                booking.DeliveredAt = DateTime.UtcNow;
                booking.DeliveryDateTime = DateTime.UtcNow;
                await _notificationService.SendNotificationAsync(
                    booking.CustomerId,
                    "Cargo Delivered",
                    $"Your cargo has been delivered successfully!",
                    NotificationType.CargoDelivered,
                    booking.Id.ToString()
                );
                break;
            case BookingStatus.Arrived:
                await _notificationService.SendNotificationAsync(
                    booking.CustomerId,
                    "Driver Arrived",
                    $"Driver has arrived at pickup location.",
                    NotificationType.DriverArrived,
                    booking.Id.ToString()
                );
                break;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelBookingAsync(int bookingId, string reason)
    {
        var booking = await GetBookingByIdAsync(bookingId);
        if (booking == null)
            return false;

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;
        booking.CancellationReason = reason;

        await _context.SaveChangesAsync();

        await _notificationService.SendNotificationAsync(
            booking.CustomerId,
            "Booking Cancelled",
            $"Booking {booking.BookingNumber} has been cancelled.",
            NotificationType.BookingCancelled,
            booking.Id.ToString()
        );

        return true;
    }

    public async Task<bool> AddLocationUpdateAsync(int bookingId, double latitude, double longitude, string? notes = null)
    {
        var locationUpdate = new LocationUpdate
        {
            BookingId = bookingId,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Timestamp = DateTime.UtcNow
        };

        _context.LocationUpdates.Add(locationUpdate);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<LocationUpdate>> GetBookingLocationHistoryAsync(int bookingId)
    {
        return await _context.LocationUpdates
            .Where(l => l.BookingId == bookingId)
            .OrderBy(l => l.Timestamp)
            .ToListAsync();
    }

    public async Task<decimal> CalculatePriceAsync(double distance, double weight, CargoType cargoType)
    {
        decimal basePrice = 5.00m;
        decimal pricePerKm = 2.50m;
        decimal pricePerKg = 0.50m;

        decimal cargoTypeMultiplier = cargoType switch
        {
            CargoType.Documents => 1.0m,
            CargoType.Electronics => 1.3m,
            CargoType.Furniture => 1.5m,
            CargoType.Food => 1.2m,
            CargoType.Medical => 1.4m,
            CargoType.Industrial => 1.6m,
            _ => 1.0m
        };

        decimal totalPrice = basePrice + 
                           ((decimal)distance * pricePerKm) + 
                           ((decimal)weight * pricePerKg);
        
        totalPrice *= cargoTypeMultiplier;

        return await Task.FromResult(Math.Round(totalPrice, 2));
    }

    public async Task<List<Booking>> GetActiveBookingsForDriverAsync(string driverId)
    {
        return await _context.Bookings
            .Include(b => b.Customer)
            .Where(b => b.DriverId == driverId && 
                       (b.Status == BookingStatus.Accepted || 
                        b.Status == BookingStatus.DriverEnRoute || 
                        b.Status == BookingStatus.Arrived ||
                        b.Status == BookingStatus.PickedUp ||
                        b.Status == BookingStatus.InTransit))
            .OrderBy(b => b.PickupDateTime)
            .ToListAsync();
    }

    public async Task<Dictionary<string, object>> GetBookingStatisticsAsync(string? userId = null)
    {
        var query = _context.Bookings.AsQueryable();
        
        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(b => b.CustomerId == userId || b.DriverId == userId);
        }

        var stats = new Dictionary<string, object>
        {
            ["TotalBookings"] = await query.CountAsync(),
            ["CompletedBookings"] = await query.CountAsync(b => b.Status == BookingStatus.Delivered),
            ["ActiveBookings"] = await query.CountAsync(b => 
                b.Status != BookingStatus.Delivered && 
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.Failed),
            ["CancelledBookings"] = await query.CountAsync(b => b.Status == BookingStatus.Cancelled),
            ["TotalRevenue"] = await query.Where(b => b.Status == BookingStatus.Delivered)
                                          .SumAsync(b => b.FinalPrice ?? b.EstimatedPrice)
        };

        return stats;
    }

    private string GenerateBookingNumber()
    {
        return $"CF{DateTime.UtcNow:yyyyMMdd}{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper()}";
    }

    private string GenerateTrackingCode()
    {
        return $"TRK{Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper()}";
    }
}
