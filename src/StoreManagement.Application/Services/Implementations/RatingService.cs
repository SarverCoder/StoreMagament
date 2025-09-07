using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Ratings;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class RatingService : IRatingService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    public RatingService(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }


    public async Task<ApiResult<ProductRatingGetDto>> AddRatingAsync(long userId, ProductRatingCreateDto dto)
    {
        var product = await _context.Products
            .Include(p => p.ProductRatings)
            .FirstOrDefaultAsync(p => p.Id == dto.ProductId);

        if (product == null)
            return ApiResult<ProductRatingGetDto>.Failure(["Product not found"]);

        if (dto.Rating < 1 || dto.Rating > 5)
            return ApiResult<ProductRatingGetDto>.Failure(["Rating must be between 1 and 5"]);

        // Bitta user bitta productga faqat bitta baho bera oladi
        var existingRating = product.ProductRatings.FirstOrDefault(r => r.UserId == userId);
        if (existingRating != null)
        {
            existingRating.Rating = dto.Rating;
            existingRating.Comment = dto.Comment;
        }
        else
        {
            var rating = new ProductRating
            {
                UserId = userId,
                ProductId = dto.ProductId,
                Rating = dto.Rating,
                Comment = dto.Comment
            };
            product.ProductRatings.Add(rating);
        }

        await _context.SaveChangesAsync();

        var result = _mapper.Map<ProductRatingGetDto>(existingRating ?? product.ProductRatings.Last());
        return ApiResult<ProductRatingGetDto>.Success(result);
    }

    public async Task<ApiResult<double>> GetAverageRatingAsync(long productId)
    {
        var ratings = await _context.ProductRatings
            .Where(r => r.ProductId == productId)
            .ToListAsync();

        if (!ratings.Any())
            return ApiResult<double>.Success(0);

        var avg = ratings.Average(r => r.Rating);
        return ApiResult<double>.Success(avg);
    }

    public async Task<ApiResult<ProductRatingGetDto>> AddSellerReplyAsync(SellerReplyDto dto)
    {
        var rating = await _context.ProductRatings
            .Include(x => x.User)
            .FirstOrDefaultAsync(r => r.Id == dto.RatingId);
        if (rating == null)
            return ApiResult<ProductRatingGetDto>.Failure(["Rating not found"]);

        rating.SellerReply = dto.Reply;
        await _context.SaveChangesAsync();

        var res = _mapper.Map<ProductRatingGetDto>(rating);

        return ApiResult<ProductRatingGetDto>.Success(res);
    }

    public async Task<List<ProductRatingGetDto>> GetRatingsByProductIdAsync(long productId)
    {
        var ratings = await _context.ProductRatings
            .Include(r => r.User) // username olish uchun
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreateAt)
            .ToListAsync();

        var result = _mapper.Map<List<ProductRatingGetDto>>(ratings);

        return result;
    }

    public async Task<List<ProductRatingGetDto>> GetRatingsByUserIdAsync(long userId)
    {
        var ratings = await _context.ProductRatings
            .Include(r => r.Product) // mahsulot nomi olish uchun
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreateAt)
            .ToListAsync();

        var result = _mapper.Map<List<ProductRatingGetDto>>(ratings);
        return result;
    }

    public async Task<ProductRatingGetDto> GetRatingByIdAsync(long id)
    {
        var rating = await _context.ProductRatings
            .Include(r => r.User)
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rating == null)
            throw new NotFoundException("Rating not found");

        var result = _mapper.Map<ProductRatingGetDto>(rating);

        return result;
    }
}