using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.DemoRequests;
using StoreManagement.Application.Services;
using StoreManagement.Domain.Enums;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DemoRequestController : ControllerBase
{   
    private readonly IDemoRequestService _demoRequestService;

    public DemoRequestController(IDemoRequestService demoRequestService)
    {
        _demoRequestService = demoRequestService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateDemo(CreateDemoRequestDto dto)
    {
        var res = await _demoRequestService.CreateDemoRequestAsync(dto);

        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRequests()
    {
        return Ok(await _demoRequestService.GetDemoRequestsAsync());
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateStatus(long id, DemoStatus status)
    {
        return Ok(await _demoRequestService.UpdateStatusAsync(id, status));
    }

}
