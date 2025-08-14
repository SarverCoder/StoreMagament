using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Image : BaseEntity
{
    public string ImageName { get; set; }
    public string ImageUrl { get; set; }
}