using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Favorites;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FavoriteController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoriteController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    /// <summary>
    /// Mahsulotni sevimlilarga qo‘shish
    /// </summary>
    [HttpPost("add")]
    public async Task<IActionResult> AddFavorite([FromBody] CreateFavoriteDto dto)
    {
        var result = await _favoriteService.AddFavoriteAsync(dto);
        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Mahsulotni sevimlilardan o‘chirish
    /// </summary>
    [HttpDelete("remove")]
    public async Task<IActionResult> RemoveFavorite([FromQuery] long userId, [FromQuery] long productId)
    {
        var result = await _favoriteService.RemoveFavorite(userId, productId);
        if (!result.Succeeded)
            return NotFound(result);

        return Ok(result);
    }

    /// <summary>
    /// Foydalanuvchining barcha sevimlilari
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserFavorites(long userId, string language = "uz")
    {
        var favorites = await _favoriteService.GetUserFavorites(userId, language);
        return Ok(favorites);
    }

    /// <summary>
    /// Sevimlilar soni
    /// </summary>
    [HttpGet("count/{userId}")]
    public async Task<IActionResult> GetFavoriteCount(long userId)
    {
        var count = await _favoriteService.GetFavoriteCountAsync(userId);
        return Ok(count);
    }
}
