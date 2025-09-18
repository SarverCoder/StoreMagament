using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Banners;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BannerController : ControllerBase
{
    private readonly IBannerService _bannerService;

    public BannerController(IBannerService bannerService)
    {
        _bannerService = bannerService;
    }

    [HttpPost("buy-banner")]
    public async Task<IActionResult> BuyBanner(long storeId, BuyBannerDto dto)
    {
        return Ok(await _bannerService.BuyBannerAsync(storeId, dto));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllBanners()
    {
        return Ok(await _bannerService.GetAllBannersAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBannerById(long id)
    {
        return Ok(await _bannerService.GetBannerByIdAsync(id));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBannerById(long id)
    {
        return Ok(await _bannerService.DeleteBannerAsync(id));
    }
}
