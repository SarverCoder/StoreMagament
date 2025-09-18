using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Banners;

namespace StoreManagement.Application.Services;

public interface IBannerService
{
    Task<ApiResult<string>> BuyBannerAsync(long storeId, BuyBannerDto dto);
    Task<List<BannerDto>> GetAllBannersAsync();
    Task<BannerDto> GetBannerByIdAsync(long id);
    Task<ApiResult<string>> DeleteBannerAsync(long id);
    
}   