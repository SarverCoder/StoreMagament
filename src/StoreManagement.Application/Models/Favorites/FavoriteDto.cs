namespace StoreManagement.Application.Models.Favorites;

public class FavoriteDto
{
    public long ProductId { get; set; }
    public string? ProductName { get; set; }
    public decimal SellPrice { get; set; }
}