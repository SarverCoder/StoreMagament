using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class CustomerFeedback : BaseEntity
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    public int? OrderId { get; set; }
    public Order Order { get; set; }
    public string Comment { get; set; }
    public int Rating { get; set; } // 1-5 oralig'ida
    public DateTime FeedbackDate { get; set; }
    public bool IsPublic { get; set; }
}