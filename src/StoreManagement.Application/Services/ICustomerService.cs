using StoreManagement.Application.Models.Customer;

namespace StoreManagement.Application.Services;

public interface ICustomerService
{
    Task CreateAsync(CustomerCreateDto dto);
    Task<List<CustomerGetDto>> GetAllAsync();
    Task UpdateAsync(long id, CustomerUpdateDto dto);
    Task DeleteAsync(long id);
}
