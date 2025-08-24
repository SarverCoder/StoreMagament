using Microsoft.AspNetCore.SignalR;
using StoreManagement.Application.Hubs;

namespace StoreManagement.Application.Services.Implementations;

public class NotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationService(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendDemoRequestNotificationAsync(string message, object data = null)
    {
        await _hubContext.Clients.All.SendAsync("DemoRequestCreated", new
        {
            message = message,
            data = data,
            timestamp = DateTime.UtcNow
        });
    }

    public async Task SendToUserAsync(string userId, string message, object data = null)
    {
        await _hubContext.Clients.User(userId).SendAsync("Notification", new
        {
            message = message,
            data = data,
            timestamp = DateTime.UtcNow
        });
    }

    public async Task SendToGroupAsync(string groupName, string message, object data = null)
    {
        await _hubContext.Clients.Group(groupName).SendAsync("Notification", new
        {
            message = message,
            data = data,
            timestamp = DateTime.UtcNow
        });
    }
}