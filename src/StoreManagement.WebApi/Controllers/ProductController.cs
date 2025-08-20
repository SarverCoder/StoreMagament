using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Products;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ProductController(IProductService productService, IHttpContextAccessor httpContextAccessor)
    {
        _productService = productService;
        _httpContextAccessor = httpContextAccessor;
    }

    private string GetBaseUrl()
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        if (request == null)
            return string.Empty;

        return $"{request.Scheme}://{request.Host}";
    }

    private void SetImagesBaseUrl(ProductGetDto product)
    {
        if (product?.Images == null)
            return;

        var baseUrl = GetBaseUrl();

        foreach (var image in product.Images)
        {
            image.ImageUrl = $"{baseUrl}/images/{image.ImageName}";
        }
    }

    private void SetImagesBaseUrl(IEnumerable<ProductGetDto> products)
    {
        if (products == null)
            return;

        foreach (var product in products)
            SetImagesBaseUrl(product);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(ProductCreateDto productDto)
    {
        var product = await _productService.CreateAsync(productDto);
        SetImagesBaseUrl(product);
        return Ok(product);
    }

    [HttpGet("store/{storeId}")]
    public async Task<IActionResult> GetAllAsync(long storeId,string? language)
    {
        var products = await _productService.GetAllAsync(storeId, language);
        SetImagesBaseUrl(products);
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id, string? language)
    {
        var product = await _productService.GetByIdAsync(id, language);
        SetImagesBaseUrl(product);
        return Ok(product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateById(long id, ProductUpdateDto model)
    {
        var updated = await _productService.UpdateAsync(id, model);
        SetImagesBaseUrl(updated);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteById(long id)
    {
        var result = await _productService.DeleteAsync(id);
        return Ok(result);
    }



}
