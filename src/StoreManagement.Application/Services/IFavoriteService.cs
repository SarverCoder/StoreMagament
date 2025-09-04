using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Favorites;

namespace StoreManagement.Application.Services;

public interface IFavoriteService
{
    Task<ApiResult<string>> AddFavoriteAsync(CreateFavoriteDto dto);
    Task<ApiResult<string>> RemoveFavorite(long userId, long productId);
    Task<List<FavoriteDto>> GetUserFavorites(long userId, string language);
    Task<int> GetFavoriteCountAsync(long userId);
}   