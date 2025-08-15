using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Categories;

namespace StoreManagement.Application.Services;

public interface ICategoryService
{
    Task<ApiResult<string>> CreateCategory(CategoryCreateDto categoryCreateDto);
    Task<ApiResult<string>> UpdateCategory(long categoryId, CategoryUpdateDto categoryUpdateDto);
    Task<ApiResult<string>> DeleteCategory(long categoryId);
    Task<CategoryGetDto> GetCategoryById(long categoryId, string language);
    Task<List<CategoryGetDto>> GetAllCategories(string language);
}
