using CargoFlow.Models;

namespace CargoFlow.Services;

public interface IDriverService
{
    Task<List<ApplicationUser>> GetAvailableDriversAsync(double latitude, double longitude, double radiusKm = 10);
    Task<bool> UpdateDriverLocationAsync(string driverId, double latitude, double longitude);
    Task<bool> UpdateDriverAvailabilityAsync(string driverId, bool isAvailable);
    Task<ApplicationUser?> GetDriverDetailsAsync(string driverId);
    Task<Dictionary<string, object>> GetDriverStatisticsAsync(string driverId);
    Task<bool> UpdateDriverRatingAsync(string driverId, int newRating);
}
