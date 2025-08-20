using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Employees;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

  
    [HttpGet("store/{storeId}")]
    public async Task<IActionResult> GetAll(long storeId)
    {
        var employees = await _employeeService.GetAllEmployeesAsync(storeId);
        return Ok(employees);
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        var employee = await _employeeService.GetEmployeeByIdAsync(id);
        if (employee == null)
            return NotFound("Employee not found");

        return Ok(employee);
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _employeeService.CreateEmployeeAsync(dto);
        return Ok(result);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateEmployeeDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _employeeService.UpdateEmployeeAsync(id, dto);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var result = await _employeeService.DeleteEmployeeAsync(id);
        return Ok(result);
    }
}
