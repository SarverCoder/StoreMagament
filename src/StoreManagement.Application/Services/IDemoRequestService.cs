using StoreManagement.Application.Models;
using StoreManagement.Application.Models.DemoRequests;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Services;

public interface IDemoRequestService
{
    Task<ApiResult<string>> CreateDemoRequestAsync(CreateDemoRequestDto dto);
    Task<List<DemoRequestDto>> GetDemoRequestsAsync();
    Task<ApiResult<string>> UpdateStatusAsync(long id, DemoStatus status);
    Task<ApiResult<string>> DeleteDemoRequestAsync(long id);
}