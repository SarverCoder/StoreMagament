using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Ratings;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RatingController : ControllerBase
{
    private readonly IRatingService _ratingService;

    public RatingController(IRatingService ratingService)
    {
        _ratingService = ratingService;
    }

    [HttpPost]
    public async Task<IActionResult> AddRating(long userId, ProductRatingCreateDto dto)
    {
        var result = await _ratingService.AddRatingAsync(userId, dto);

        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpGet("average-rating/{productId}")]
    public async Task<IActionResult> GetAverageRating(long productId)
    {
        return Ok(await _ratingService.GetAverageRatingAsync(productId));
    }

    [HttpPost("reply")]
    public async Task<IActionResult> AddSellerReply(SellerReplyDto dto)
    {
        var result = await _ratingService.AddSellerReplyAsync(dto);

        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetRatingsByProductId(long productId)
    {
        return Ok(await _ratingService.GetRatingsByProductIdAsync(productId));
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetRatingsByUserId(long userId)
    {
        return Ok(await _ratingService.GetRatingsByUserIdAsync(userId));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRatingById(long id)
    {
        return Ok(await _ratingService.GetRatingByIdAsync(id));
    }

}
