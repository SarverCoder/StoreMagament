namespace StoreManagement.Application.Models.Customer;

public class CustomerGetDto
{
    public long Id { get; set; }
    public string? CustomerName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string CustomerStatus { get; set; } 
    public DateTime? DateOfBirth { get; set; }
    public decimal TotalPurchase { get; set; }
}
