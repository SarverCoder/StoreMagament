namespace StoreManagement.Application.Models.Ratings;

public class ProductRatingCreateDto
{
    public long ProductId { get; set; }
    public int Rating { get; set; } // 1-5
    public string? Comment { get; set; }
}