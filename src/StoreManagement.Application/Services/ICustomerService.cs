using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Customer;

namespace StoreManagement.Application.Services;

public interface ICustomerService
{
    Task<ApiResult<string>> CreateAsync(CustomerCreateDto dto);
    Task<List<CustomerGetDto>> GetAllAsync(long storeId);
    Task<ApiResult<string>> UpdateAsync(long id, CustomerUpdateDto dto);
    Task<CustomerGetDto> GetByIdAsync(long id);
    Task<ApiResult<string>> DeleteAsync(long id);
}
