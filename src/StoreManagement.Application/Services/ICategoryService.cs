using StoreManagement.Application.Models.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagement.Application.Services;

public interface ICategoryService
{
    Task CreateCategory(CategoryCreateDto categoryCreateDto);
    Task UpdateCategory(long categoryId, CategoryUpdateDto categoryUpdateDto);
    Task DeleteCategory(long categoryId);
    Task<CategoryGetDto> GetCategoryById(long categoryId,string language);
    Task<List<CategoryGetDto>> GetAllCategories(string language);
}
