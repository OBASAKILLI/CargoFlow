using CargoFlow.Models;

namespace CargoFlow.Services;

public interface INotificationService
{
    Task SendNotificationAsync(string userId, string title, string message, NotificationType type, string? relatedEntityId = null);
    Task<List<Notification>> GetUserNotificationsAsync(string userId, bool unreadOnly = false);
    Task<bool> MarkAsReadAsync(int notificationId);
    Task<bool> MarkAllAsReadAsync(string userId);
    Task<int> GetUnreadCountAsync(string userId);
}
