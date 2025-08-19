using StoreManagement.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManagement.Domain.Entities;

public class Delivery : Auditable
{
    public DateTime DeliveryDate { get; set; } 
    public string DeliveryAddress { get; set; }
    public string Status { get; set; } 
    public decimal DeliveryFee { get; set; } // Yetkazib berish haqi
    public long OrderId { get; set; } 
    public Order Order { get; set; }
    public long? EmployeeId { get; set; }
    public Employee Employee { get; set; }

}