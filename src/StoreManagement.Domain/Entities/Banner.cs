using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Banner : BaseEntity
{
    public long StoreId { get; set; }
    public Store Store { get; set; }    
    public string ImagePath { get; set; }
    public string? Link { get; set; }
    public DateTime StartDate { get; set; } 
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }  
    public int Day { get; set; }
    public string? Description { get; set; }
    public string StoreName { get; set; }
    public string Address { get; set; }
    public bool IsActive { get; set; }  
}