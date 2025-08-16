using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Stories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagement.Application.Services;

public interface IStoreService
{
    Task<ApiResult<string>> CreateAsync(StoreCreateDto dto);
    Task<List<StoreGetDto>> GetAllAsync();
    Task<StoreGetDto> GetByIdAsync(long id);
    Task<ApiResult<string>> UpdateAsync(long id, StoreUpdateDto dto);
    Task<ApiResult<string>> DeleteAsync(long id);
}
