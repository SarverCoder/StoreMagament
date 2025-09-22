using Microsoft.AspNetCore.SignalR;

namespace StoreManagement.Application.Hubs;

public class NotificationHub : Hub
{

    // Adminlar guruhiga qo‘shilish
    public async Task JoinAdmins()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
    }

    public async Task LeaveAdmins()
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Admins");
    }

    // Store uchun guruh
    public async Task JoinStore(long storeId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"store-{storeId}");
    }

    public async Task LeaveStore(long storeId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"store-{storeId}");
    }

    // User uchun shaxsiy guruh
    public async Task JoinUser(long userId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");
    }

    public async Task LeaveUser(long userId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"User-{userId}");
    }
}