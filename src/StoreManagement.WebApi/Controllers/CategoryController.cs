using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Categories;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[ApiController]
[Route("api/category")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;
    public CategoryController(ICategoryService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<CategoryGetDto>>> GetAll(string language)
        => Ok(await _service.GetAllCategories(language));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CategoryGetDto>> GetById(long id,string language)
        => Ok(await _service.GetCategoryById(id,language));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoryCreateDto dto)
    {
       var result = await _service.CreateCategory(dto);
        return Ok(result); 
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] CategoryUpdateDto dto)
    {
       var result = await _service.UpdateCategory(id, dto);
        return Ok(result);
    }


    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
       var result = await _service.DeleteCategory(id);
        return Ok(result);
    }
}
