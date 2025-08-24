namespace StoreManagement.Application.Services;

public interface INotificationService
{

    Task SendDemoRequestNotificationAsync(string message, object data = null);
    Task SendToUserAsync(string userId, string message, object data = null);
    Task SendToGroupAsync(string groupName, string message, object data = null);
}