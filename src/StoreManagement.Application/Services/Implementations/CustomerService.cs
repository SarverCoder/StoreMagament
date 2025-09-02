using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Customer;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;


namespace StoreManagement.Application.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly DatabaseContext _context;
        private readonly IMapper _mapper;

        public CustomerService(DatabaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }



        public async Task<CustomerGetDto> CreateAsync(CustomerCreateDto dto)
        {
            if (dto == null)
                throw new ValidationException("Customer cannot be null");

            var customer = await _context.Customers.FirstOrDefaultAsync(x => x.PhoneNumber == dto.PhoneNumber && x.StoreId == dto.StoreId);

            if (customer is not null)
            {
                return _mapper.Map<CustomerGetDto>(customer);
            }

            var entity = _mapper.Map<Customer>(dto);

            await _context.Customers.AddAsync(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<CustomerGetDto>(entity);
        }

        public async Task<ApiResult<string>> DeleteAsync(long id)
        {
            var entity = await _context.Customers.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new NotFoundException("Customer Not Found");

            _context.Customers.Remove(entity);
            await _context.SaveChangesAsync();
            return ApiResult<string>.Success("Customer deleted successfully");
        }

        public async Task<List<CustomerGetDto>> GetAllAsync(long storeId)
        {
            var customers = await _context.Customers
                .Where(x => x.StoreId == storeId)
                .ToListAsync();

            return _mapper.Map<List<CustomerGetDto>>(customers);
        }

        public async Task<CustomerGetDto> GetByIdAsync(long id)
        {
            var entity = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
                throw new NotFoundException($"This {id} Customer not Found");

            return _mapper.Map<CustomerGetDto>(entity);
        }

        public async Task<ApiResult<string>> UpdateAsync(long id, CustomerUpdateDto dto)
        {
            var entity = await _context.Customers.FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new NotFoundException("Mijoz topilmadi");

            _mapper.Map(dto, entity);
            await _context.SaveChangesAsync();

            return ApiResult<string>.Success("Customer updated successfully");
        }
    }
}
