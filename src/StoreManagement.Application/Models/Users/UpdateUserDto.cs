namespace StoreManagement.Application.Models.Users;

public class UpdateUserDto
{
    public string FullName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; }
}