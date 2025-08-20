using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Customer;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")] 
[ApiController]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _service;

    public CustomerController(ICustomerService service)
    {
        _service = service;
    }


    [HttpGet("store/{storeId}")]
    public async Task<ActionResult<List<CustomerGetDto>>> GetAll(long storeId)
    {
        var result = await _service.GetAllAsync(storeId);
        return result;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
    {
       var result = await _service.CreateAsync(dto);
        return Ok(result); 
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] CustomerUpdateDto dto)
    {
      var result =  await _service.UpdateAsync(id, dto);
        return Ok(result);
    }


   

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerGetDto>> GetById(long id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
      var result =  await _service.DeleteAsync(id);
        return Ok(result);
    }
}