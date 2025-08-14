using AutoMapper;
using IdentityModel.Client;
using Microsoft.EntityFrameworkCore;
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

    public async Task CreateCategory(CategoryCreateDto categoryCreateDto)
    {
       if(categoryCreateDto.Translations == null || categoryCreateDto == null)
        {
            throw new ValidationException( "Category translations cannot be null");
        }
        var category = _mapper.Map<Category>(categoryCreateDto);
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCategory(long categoryId)
    {
        var entity = await _context.Categories
                .Include(c => c.Translations)
                .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (entity == null) throw new NotFoundException("Category not found");

        _context.CategoryTranslations.RemoveRange(entity.Translations); 
        _context.Categories.Remove(entity);                            
        await _context.SaveChangesAsync();
    }

    public async Task<List<CategoryGetDto>> GetAllCategories()
    {
        var categories = await _context.Categories
            .Include(c => c.Translations)
            .ToListAsync();

        return _mapper.Map<List<CategoryGetDto>>(categories);
    }


    public async Task<CategoryGetDto> GetCategoryById(long categoryId)
    {
        var category = await _context.Categories
            .Include(c => c.Translations)
            .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (category == null)
            throw new NotFoundException("Category not found");

        return _mapper.Map<CategoryGetDto>(category);
    }


    public async Task UpdateCategory(long categoryId, CategoryUpdateDto categoryUpdateDto)
    {
        var category = await _context.Categories
            .Include(c => c.Translations)
            .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (category == null)
            throw new NotFoundException("Category not found");

        if (categoryUpdateDto.Translations == null || categoryUpdateDto.Translations.Count < 2)
            throw new ValidationException("Exactly two translations are required");


        var updateCategory = _mapper.Map<CategoryGetDto>(category);


        foreach (var translation in categoryUpdateDto.Translations)
        {
            var existingTranslation = category.Translations
                .FirstOrDefault(t => t.Language == translation.Language);
            if (existingTranslation != null)
            {
                existingTranslation.CategoryName = translation.CategoryName;
            }
           
        }
        _context.CategoryTranslations.UpdateRange(category.Translations);
    }

}
