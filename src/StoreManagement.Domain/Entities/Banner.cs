using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Banner : Auditable
{
    public long StoreId { get; set; }
    public Store Store { get; set; }    
    public string ImagePath { get; set; }
    public int Day { get; set; }    
    
}