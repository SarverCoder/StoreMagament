using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Tariffs;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TariffController : ControllerBase
{
    private readonly ITariffService _tariffService;

    public TariffController(ITariffService tariffService)
    {
        _tariffService = tariffService;
    }


    [HttpPost("assign-tariff")]
    public async Task<IActionResult> AssignTariff(long storeId, long tariffId)
    {
        return Ok(await _tariffService.AssignTariffAsync(storeId, tariffId));
    }

    [HttpGet("current-tariff")]
    public async Task<IActionResult> CurrentTariff(long storeId)
    {
        return Ok(await _tariffService.GetCurrentTariffAsync(storeId));
    }

    [HttpGet("tariff-history")]
    public async Task<IActionResult> TariffHistory(long storeId)
    {
        return Ok(await _tariffService.GetTariffHistoryAsync(storeId));
    }

    [HttpPost]
    public async Task<IActionResult> CreateTariff(CreateTariffDto dto)
    {
        var res = await _tariffService.CreateTariffAsync(dto);

        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTariffs()
    {
        return Ok(await _tariffService.GetTariffListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdTariff(long id)
    {
        return Ok(await _tariffService.GetTariffByIdAsync(id));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTariff(long id, UpdateTariffDto dto)
    {
        return Ok(await _tariffService.UpdateTariffAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTariff(long id)
    {
        return Ok(await _tariffService.DeleteTariffAsync(id));
    }
}
