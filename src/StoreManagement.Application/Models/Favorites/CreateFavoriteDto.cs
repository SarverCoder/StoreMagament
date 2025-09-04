namespace StoreManagement.Application.Models.Favorites;

public class CreateFavoriteDto
{
    public long UserId { get; set; }
    public long ProductId { get; set; }
}