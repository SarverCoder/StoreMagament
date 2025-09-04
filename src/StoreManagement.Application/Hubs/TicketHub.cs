using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace StoreManagement.Application.Hubs;


public class TicketHub : Hub
{

    /// <summary>
    /// Ticket guruhiga qo‘shish
    /// </summary>
    public async Task JoinTicketGroup(long ticketId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"ticket-{ticketId}");
    }

    /// <summary>
    /// Ticket guruhidan chiqish
    /// </summary>
    public async Task LeaveTicketGroup(long ticketId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"ticket-{ticketId}");
    }

    /// <summary>
    /// Adminlar uchun umumiy guruh
    /// </summary>
    public async Task JoinAdminsGroup()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "admins");
    }

    /// <summary>
    /// Store foydalanuvchisini guruhga qo‘shish
    /// </summary>
    public async Task JoinStoreGroup(long storeId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"store-{storeId}");
    }
}