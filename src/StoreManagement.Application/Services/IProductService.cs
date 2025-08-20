using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Products;

namespace StoreManagement.Application.Services;

public interface IProductService
{
    Task<ProductGetDto> CreateAsync(ProductCreateDto productDto);
    Task<ProductGetDto> GetByIdAsync(long id, string language);
    Task<IEnumerable<ProductGetDto>> GetAllAsync(long storeId,string language);
    Task<ProductGetDto> UpdateAsync(long id, ProductUpdateDto productDto);
    Task<ApiResult<string>> DeleteAsync(long id);

}