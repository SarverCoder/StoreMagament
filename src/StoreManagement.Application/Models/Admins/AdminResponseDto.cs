using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Admins;

public class AdminResponseDto
{
    public long Id { get; set; }
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public string? PhotoPath { get; set; }
    public string AdminRole { get; set; }
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}