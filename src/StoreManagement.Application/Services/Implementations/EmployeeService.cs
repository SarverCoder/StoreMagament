using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Helpers.PasswordHasher;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Employees;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;


namespace StoreManagement.Application.Services.Implementations;

public class EmployeeService : IEmployeeService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;

    public EmployeeService(
        DatabaseContext context,
        IMapper mapper, 
        IPasswordHasher passwordHasher)
    {
        _context = context;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
    }

    public async Task<ApiResult<string>> CreateEmployeeAsync(CreateEmployeeDto model)
    {
        var existingEmployee = await _context.Employees.AnyAsync(x => x.UserName == model.UserName);

        if (existingEmployee)
        {
            throw new ValidationException("Bunday usernameda foydalanuvchi mavjud");
        }

        var salt = Guid.NewGuid().ToString();
        var hash = _passwordHasher.Encrypt(model.Password, salt);

        var employee = new Employee
        {
            FullName = model.FullName,
            UserName = model.UserName,
            PhoneNumber = model.PhoneNumber,
            PasswordSalt = salt,
            PasswordHash = hash,
            DateOfBirth = model.DateOfBirth,
            Salary = model.Salary,
            Precent = model.Precent,
            EmployeeStatus = model.EmployeeStatus,
            StoreId = model.StoreId,
            IsGlobalAdmin = model.IsGlobalAdmin
        };

        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Employee Successfully created");

    }

    public async Task<List<EmployeeDto>> GetAllEmployeesAsync(long storeId)
    {
        var employees = await _context.Employees
            .Where(x => x.StoreId == storeId).ToListAsync();

        var result = _mapper.Map<List<EmployeeDto>>(employees);

        return result;
    }

    public async Task<EmployeeDto> GetEmployeeByIdAsync(long id)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);

        var result = _mapper.Map<EmployeeDto>(employee);

        return result;
    }

    public async Task<ApiResult<string>> UpdateEmployeeAsync(long id, UpdateEmployeeDto model)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);

        if (employee is null)
            throw new NotFoundException("Employee not found");

        // DTO → Entity mapping
        _mapper.Map(model, employee);

        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Employee successfully updated");
    }

    public async Task<ApiResult<string>> DeleteEmployeeAsync(long id)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);

        if (employee is null)
            throw new NotFoundException("Employee not found");

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Employee successfully deleted");
    }
}