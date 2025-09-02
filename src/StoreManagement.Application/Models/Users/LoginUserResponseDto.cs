namespace StoreManagement.Application.Models.Users;

public class LoginUserResponseDto
{
    public long Id { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; }
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}