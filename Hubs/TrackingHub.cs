using Microsoft.AspNetCore.SignalR;

namespace CargoFlow.Hubs;

public class TrackingHub : Hub
{
    public async Task JoinBookingGroup(string bookingId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"booking_{bookingId}");
    }

    public async Task LeaveBookingGroup(string bookingId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"booking_{bookingId}");
    }

    public async Task UpdateLocation(string bookingId, double latitude, double longitude)
    {
        await Clients.Group($"booking_{bookingId}").SendAsync("LocationUpdated", new
        {
            BookingId = bookingId,
            Latitude = latitude,
            Longitude = longitude,
            Timestamp = DateTime.UtcNow
        });
    }

    public async Task UpdateBookingStatus(string bookingId, string status)
    {
        await Clients.Group($"booking_{bookingId}").SendAsync("StatusUpdated", new
        {
            BookingId = bookingId,
            Status = status,
            Timestamp = DateTime.UtcNow
        });
    }

    public async Task SendNotification(string userId, string title, string message)
    {
        await Clients.User(userId).SendAsync("ReceiveNotification", new
        {
            Title = title,
            Message = message,
            Timestamp = DateTime.UtcNow
        });
    }
}
