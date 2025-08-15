using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models.Customer;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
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



        public async Task CreateAsync(CustomerCreateDto dto)
        {
            if (dto == null)
                throw new ValidationException("Customer cannot be null");
            var entity = _mapper.Map<Customer>(dto);
            entity.CustomerStatus = CustomerType.Regular; // Default status
            _context.Customers.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await _context.Customers.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new NotFoundException("Customer Not Found");

            _context.Customers.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<CustomerGetDto>> GetAllAsync()
        {
            var customers = await _context.Customers
                .Include(c => c.Orders)
                .ToListAsync();

            return _mapper.Map<List<CustomerGetDto>>(customers);
        }

        public async Task UpdateAsync(long id, CustomerUpdateDto dto)
        {
            var entity = await _context.Customers.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new NotFoundException("Mijoz topilmadi");

            _mapper.Map(dto, entity);
            await _context.SaveChangesAsync();
        }
    }
}
