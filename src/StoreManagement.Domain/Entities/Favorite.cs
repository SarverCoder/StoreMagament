using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Favorite : Auditable
{
    public long UserId { get; set; }
    public User User { get; set; }

    public long ProductId { get; set; }
    public Product Product { get; set; }
}