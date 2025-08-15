using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Customer;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")] // -> api/customers
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service)
    {
        _service = service;
    }


    [HttpGet]
    [ProducesResponseType(typeof(List<CustomerGetDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CustomerGetDto>>> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
    {
        await _service.CreateAsync(dto);
        return NoContent(); // Agar GetById bo'lsa, 201 CreatedAtAction qaytarish mumkin
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(long id, [FromBody] CustomerUpdateDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }


    [HttpPatch("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch(long id, [FromBody] CustomerUpdateDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }


    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(long id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}