using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Ratings;

namespace StoreManagement.Application.Services;

public interface IRatingService
{
    Task<ApiResult<ProductRatingGetDto>> AddRatingAsync(long userId, ProductRatingCreateDto dto);
    Task<ApiResult<double>> GetAverageRatingAsync(long productId);
    Task<ApiResult<ProductRatingGetDto>> AddSellerReplyAsync(SellerReplyDto dto);

    // ✅ Qo‘shimcha
    Task<List<ProductRatingGetDto>> GetRatingsByProductIdAsync(long productId);
    Task<List<ProductRatingGetDto>> GetRatingsByUserIdAsync(long userId);
    Task<ProductRatingGetDto> GetRatingByIdAsync(long id);
}   