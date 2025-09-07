namespace StoreManagement.Application.Models.Ratings;

public class ProductRatingGetDto
{
    public long Id { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public string UserName { get; set; }
    public string? SellerReply { get; set; } 
}