using CargoFlow.Models;

namespace CargoFlow.Services;

public interface IBookingService
{
    Task<Booking> CreateBookingAsync(Booking booking);
    Task<Booking?> GetBookingByIdAsync(int id);
    Task<Booking?> GetBookingByNumberAsync(string bookingNumber);
    Task<List<Booking>> GetUserBookingsAsync(string userId, UserRole role);
    Task<List<Booking>> GetPendingBookingsAsync();
    Task<bool> AcceptBookingAsync(int bookingId, string driverId);
    Task<bool> UpdateBookingStatusAsync(int bookingId, BookingStatus status);
    Task<bool> CancelBookingAsync(int bookingId, string reason);
    Task<bool> AddLocationUpdateAsync(int bookingId, double latitude, double longitude, string? notes = null);
    Task<List<LocationUpdate>> GetBookingLocationHistoryAsync(int bookingId);
    Task<decimal> CalculatePriceAsync(double distance, double weight, CargoType cargoType);
    Task<List<Booking>> GetActiveBookingsForDriverAsync(string driverId);
    Task<Dictionary<string, object>> GetBookingStatisticsAsync(string? userId = null);
}
