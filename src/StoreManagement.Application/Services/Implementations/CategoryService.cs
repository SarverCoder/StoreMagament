using AutoMapper;
using IdentityModel.Client;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Categories;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;

    public CategoryService(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ApiResult<string>> CreateCategory(CategoryCreateDto categoryCreateDto)
    {
       if(categoryCreateDto.Translations == null || categoryCreateDto == null)
        {
            throw new ValidationException( "Category translations cannot be null");
        }
        var category = _mapper.Map<Category>(categoryCreateDto);
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("Category created successfully");
    }
    public async Task<ApiResult<string>> DeleteCategory(long categoryId)
    {
        var entity = await _context.Categories
                .Include(c => c.Translations)
                .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (entity == null) throw new NotFoundException("Category not found");

        _context.CategoryTranslations.RemoveRange(entity.Translations); 
        _context.Categories.Remove(entity);                            
        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("Category deleted successfully");
    }
    public async Task<List<CategoryGetDto>> GetAllCategories(string language)
    {
        var categories = await _context.Categories
            .Where(c => c.Translations.Any(t => t.Language == language))                 // faqat moslari
            .Include(c => c.Translations.Where(t => t.Language == language))             // faqat shu til
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<List<CategoryGetDto>>(categories);
    }

    public async Task<CategoryGetDto> GetCategoryById(long categoryId, string language)
    {
        var category = await _context.Categories
            .Include(c => c.Translations)
            .Select(c => new Category
            {
                Id = c.Id,
                Translations = c.Translations
                    .Where(t => t.Language == language)
                    .ToList()
            })
            .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (category == null)
            throw new NotFoundException("Category not found");

        return _mapper.Map<CategoryGetDto>(category);
    }
    public async Task<ApiResult<string>> UpdateCategory(long categoryId, CategoryUpdateDto categoryUpdateDto)
    {
        var category = await _context.Categories
            .Include(c => c.Translations)
            .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (category == null)
            throw new NotFoundException("Category not found");

        if (categoryUpdateDto?.Translations == null || categoryUpdateDto.Translations.Count < 2)
            throw new ValidationException("Exactly two translations are required");

        // update in-place by language
        foreach (var t in categoryUpdateDto.Translations)
        {
            var existing = category.Translations
                .FirstOrDefault(x => string.Equals(x.Language, t.Language, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                existing.CategoryName = t.CategoryName;
                existing.Language = t.Language;
            }
          
        }
        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("Category updated successfully");
    }
}
