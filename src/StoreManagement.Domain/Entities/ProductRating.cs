using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class ProductRating : Auditable  
{
    public long ProductId { get; set; }
    public Product Product { get; set; }

    public long UserId { get; set; }
    public User User { get; set; }

    public int Rating { get; set; } // 1-5
    public string? Comment { get; set; }

    public string? SellerReply { get; set; }
}