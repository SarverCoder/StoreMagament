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

    // GET: api/category
    [HttpGet]
    public async Task<ActionResult<List<CategoryGetDto>>> GetAll(string language)
        => Ok(await _service.GetAllCategories(language));

    // GET: api/category/5
    [HttpGet("{id:long}")]
    public async Task<ActionResult<CategoryGetDto>> GetById(long id,string language)
        => Ok(await _service.GetCategoryById(id,language));

    // POST: api/category
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoryCreateDto dto)
    {
        await _service.CreateCategory(dto);
        return Ok(); // service qaytarmaydi, shuning uchun 200
    }

    // PUT: api/category/5
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] CategoryUpdateDto dto)
    {
        await _service.UpdateCategory(id, dto);
        return Ok();
    }

    // DELETE: api/category/5
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        await _service.DeleteCategory(id);
        return NoContent();
    }
}
