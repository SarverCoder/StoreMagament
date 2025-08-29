using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Stories;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StoresController : ControllerBase
{
    private readonly IStoreService _service;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public StoresController(IStoreService service, IHttpContextAccessor httpContextAccessor)
    {
        _service = service;
        _httpContextAccessor = httpContextAccessor;
    }
    private string GetBaseUrl()
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        if (request == null)
            return string.Empty;

        return $"{request.Scheme}://{request.Host}";
    }


    private void SetImagesBaseUrl(StoreGetDto store)
    {
        if (store?.LogoPath == null)
            return;

        var baseUrl = GetBaseUrl();

        store.LogoPath = $"{baseUrl}{store.LogoPath}";
        
    }

    private void SetImagesBaseUrl(IEnumerable<StoreGetDto> stores)
    {
        if (stores == null)
            return;

        foreach (var product in stores)
            SetImagesBaseUrl(product);
    }




    [HttpGet]
    public async Task<ActionResult<List<StoreGetDto>>> GetAll()
    {
        var result = await _service.GetAllAsync();
        SetImagesBaseUrl(result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StoreGetDto>> GetById(long id)
    {
        var result = await _service.GetByIdAsync(id);
        SetImagesBaseUrl(result);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(StoreCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id,StoreUpdateDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return Ok(result);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var result = await _service.DeleteAsync(id);
        return Ok(result);
    }

    [HttpPatch("{storeId}")]
    public async Task<IActionResult> UploadLogo(long storeId, IFormFile logo)
    {
        var result = await _service.UploadLogoAsync(storeId, logo);

        if (!result.Succeeded)
        {
            return BadRequest();
        }

        return Ok(result);

    }
}