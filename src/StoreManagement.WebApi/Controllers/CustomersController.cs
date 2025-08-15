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
        return result;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
    {
       var result = await _service.CreateAsync(dto);
        return Ok(result); 
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(long id, [FromBody] CustomerUpdateDto dto)
    {
      var result =  await _service.UpdateAsync(id, dto);
        return Ok(result);
    }


   

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(CustomerGetDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerGetDto>> GetById(long id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(long id)
    {
      var result =  await _service.DeleteAsync(id);
        return Ok(result);
    }
}