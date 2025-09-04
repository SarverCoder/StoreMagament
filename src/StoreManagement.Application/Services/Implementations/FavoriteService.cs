using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Favorites;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.Services.Implementations;

public class FavoriteService : IFavoriteService
{
    private readonly DatabaseContext _context;

    public FavoriteService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<ApiResult<string>> AddFavoriteAsync(CreateFavoriteDto dto)
    {
        var exists = await _context.Favorites
            .AnyAsync(f => f.UserId == dto.UserId && f.ProductId == dto.ProductId);

        if (exists)
            return ApiResult<string>.Failure(["Ushbu mahsulot sevimlilarda mavjud"]);

        var favorite = new Favorite
        {
            UserId = dto.UserId,
            ProductId = dto.ProductId
        };

        await _context.Favorites.AddAsync(favorite);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Mahsulot sevimlilarga qo‘shildi");
    }

    public async Task<ApiResult<string>> RemoveFavorite(long userId, long productId)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId);

        if (favorite is null)
            return ApiResult<string>.Failure(["Sevimlilar ro‘yxatida topilmadi"]);

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Mahsulot sevimlilardan o‘chirildi");
    }

    public async Task<List<FavoriteDto>> GetUserFavorites(long userId, string language)
    {
        return await _context.Favorites
            .Where(f => f.UserId == userId)
            .Include(f => f.Product)
            .ThenInclude(p => p.Translations)
            .Select(f => new FavoriteDto
            {
                ProductId = f.ProductId,
                ProductName = f.Product.Translations
                    .Where(t => t.Language == language)
                    .Select(t => t.ProductName) // masalan `Name` property bo‘lsa
                    .FirstOrDefault() ?? f.Product.ProductBrandName,
                SellPrice = f.Product.SellPrice
            })
            .ToListAsync();
    }

    public async Task<int> GetFavoriteCountAsync(long userId)
    {
        return await _context.Favorites
            .CountAsync(f => f.UserId == userId);
    }
}