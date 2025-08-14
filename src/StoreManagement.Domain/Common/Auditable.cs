namespace StoreManagement.Domain.Common;

public class Auditable : BaseEntity
{
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; } = null;
}