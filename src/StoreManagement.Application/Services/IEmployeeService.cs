using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Employees;

namespace StoreManagement.Application.Services;

public interface IEmployeeService
{
    Task<ApiResult<string>> CreateEmployeeAsync(CreateEmployeeDto model);
    Task<List<EmployeeDto>> GetAllEmployeesAsync(long storeId);
    Task<EmployeeDto> GetEmployeeByIdAsync(long id);
    Task<ApiResult<string>> UpdateEmployeeAsync(long id, UpdateEmployeeDto  model);
    Task<ApiResult<string>> DeleteEmployeeAsync(long id);
}