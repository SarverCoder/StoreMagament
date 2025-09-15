using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Orders;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    public OrderService(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ApiResult<OrderDto>> CreateOrderAsync(CreateOrderDto dto)
    {
        var customerExisting = await _context.Customers.AnyAsync(x => x.Id == dto.CustomerId);
        if (!customerExisting)
        {
            throw new NotFoundException("Foydalanuvchi topilmadi");
        }

        var saleItems = new List<OrderItem>();
        var newDebts = new List<Debt>();

        decimal discountAmount = 0;

        foreach (var item in dto.OrderItems)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null)
                throw new NotFoundException( $"Mahsulot topilmadi: ID = {item.ProductId}");

            if (item.Quantity <= 0)
                throw new NotFoundException($"Noto‘g‘ri miqdor: {item.Quantity}");

            // Inventorydan mahsulot sonini kamaytirish
            if (product.ProductCount < item.Quantity)
                throw new NotFoundException($"Yetarli mahsulot mavjud emas: {product.ProductBrandName}");

            product.ProductCount -= item.Quantity;

            var orderItem = new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                SalePrice = item.SalePrice,
                Discount = (product.SellPrice * item.Quantity) - item.SalePrice,

            };


            saleItems.Add(orderItem);
            discountAmount += orderItem.Discount;


        }

        var order = new Order
        {
            CustomerId = dto.CustomerId,
            EmployeeId = dto.EmployeeId,
            StoreId = dto.StoreId,
            ReadyDate = dto.ReadyDate,
            TotalAmount = dto.TotalAmount,
            AdvancePayment = dto.AdvancePayment,
            DiscountAmount = discountAmount,
            OriginalAmount = dto.OriginalAmount,
            RemainingAmount = dto.RemainingAmount,
            ReminingDate = dto.ReminingDate,
            Notes = dto.Notes,
            OrderItems = saleItems,
            Status = dto.Status,
            IsAllowSms = dto.IsAllowSms,
            OrderDate = dto.OrderDate ?? DateTime.UtcNow
        };

        await _context.Orders.AddAsync(order);


        foreach (var item in saleItems)
        {
            var product = await _context.Products
                .Include(p => p.Translations)
                .FirstOrDefaultAsync(p => p.Id == item.ProductId);

            if (product == null)
                continue;

            var debt = new Debt
            {
                Order = order,
                Product = product,
                StoreId = product.StoreId,
                Count = item.Quantity,
                DebtAmount = product.NaturalPrice * item.Quantity, 
                PaidAmount = 0, 
                IsFullyPaid = false
            };

            newDebts.Add(debt);
        }


        if (newDebts.Any())
                await _context.Debts.AddRangeAsync(newDebts);

        if (order.AdvancePayment > 0)
        {
            var transaction = new Transaction
            {
                Order = order,
                StoreId = order.StoreId,
                Amount = order.AdvancePayment,
                PaymentType = "Cash", // yoki dto dan olish mumkin
                Description = "Order qilinganda avans to‘landi",
                PaymentDate = DateTime.UtcNow
            };

            await _context.Transactions.AddAsync(transaction);
        }

        await _context.SaveChangesAsync();

        await _context.Entry(order).Reference(o => o.Customer).LoadAsync();
        if (order.EmployeeId.HasValue)
            await _context.Entry(order).Reference(o => o.Employee).LoadAsync();
        await _context.Entry(order).Collection(o => o.OrderItems).LoadAsync();
        foreach (var it in order.OrderItems)
            await _context.Entry(it).Reference(i => i.Product).LoadAsync();

        var result = _mapper.Map<OrderDto>(order);

        return ApiResult<OrderDto>.Success(result);

    }

    public async Task<List<OrderDto>> GetAllAsync(long storeId)
    {
        var orders = await _context.Orders
            .Where(x => x.StoreId == storeId)
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .AsSplitQuery()
            .ToListAsync();

        var result = _mapper.Map<List<OrderDto>>(orders);

        return result;
    }

    public async Task<ApiResult<string>> DeleteOrderAsync(long id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (order == null)
            throw new NotFoundException( "Buyurtma topilmadi");

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            // Skladni qaytarish
            var productIds = order.OrderItems.Select(i => i.ProductId).Distinct().ToList();
            var products = await _context.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();

            foreach (var item in order.OrderItems)
            {
                var product = products.First(p => p.Id == item.ProductId);
                product.ProductCount += item.Quantity;
            }

            _context.OrderItems.RemoveRange(order.OrderItems);
            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return ApiResult<string>.Success("Buyurtma o‘chirildi");
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }

    }

    public async Task<ApiResult<string>> UpdateOrderStatus(long id, OrderStatus status)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(x => x.Id == id);

        if (order == null)
            throw new NotFoundException("Buyrtma topilmadi");

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success($"Order status {order.Status.ToString()} ga yangilandi");

    }

    public async Task<OrderDto> GetOrderByIdAsync(long id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (order == null)
            throw new NotFoundException("Order topilmadi");


        var result = _mapper.Map<OrderDto>(order);

        return result;
    }

    public async Task<List<OrderDto>> GetOrdersByPhoneNumber(string phoneNumber)
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.Customer.PhoneNumber == phoneNumber && !o.IsDeleted)
            .AsNoTracking()
            .AsSplitQuery()
            .ToListAsync();

        if (!orders.Any())
        {
            throw new NotFoundException($"Telefon raqam bo‘yicha buyurtmalar topilmadi: {phoneNumber}");
        }

        var result = _mapper.Map<List<OrderDto>>(orders);
        return result;
    }

    public async Task<ApiResult<string>> SetDeleteStatusAsync(long id, bool isDeleted)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            throw new NotFoundException("Order not found.");

        if (order.IsDeleted == isDeleted)
        {
            return ApiResult<string>.Success(
                isDeleted
                    ? "Order already deleted"
                    : "Order already active"
            );
        }

        order.IsDeleted = isDeleted;
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success(
            isDeleted
                ? "Order deleted successfully"
                : "Order restored successfully"
        );
    }
    

    public async Task<ApiResult<string>> PaidFullOrderById(long id)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(x => x.Id == id);

        if (order is null)
        {
            throw new NotFoundException("Order topilmadi");
        }

        var paidAmount = order.RemainingAmount;

        order.AdvancePayment += order.RemainingAmount;
        order.RemainingAmount = 0;

        // Transaction qo‘shish
        var transaction = new Transaction
        {
            OrderId = order.Id,
            StoreId = order.StoreId,
            Amount = paidAmount,
            PaymentType = "Cash", // yoki parametr qilib olish mumkin
            Description = "Order Fully paid"
        };

        await _context.Transactions.AddAsync(transaction);

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Order muvaffaqiyatli yopildi");

    }

    public async Task<PaidResponseDto> PaidSomeByIdAsync(long id, decimal paid)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(x => x.Id == id);

        if (order is null)
        {
            throw new NotFoundException( $"{id} Order topilamdi");
        }

        if (paid > order.RemainingAmount)
        {
            throw new ValidationException("Payment amount exceeds the remaining balance for this order.");
        }

        order.RemainingAmount -= paid;
        order.AdvancePayment += paid;

        // Transaction qo‘shish
        var transaction = new Transaction
        {
            OrderId = order.Id,
            Amount = paid,
            PaymentType = "Cash", // yoki parametr
            Description = "Order payment"
        };

        await _context.Transactions.AddAsync(transaction);

        await _context.SaveChangesAsync();

        return new PaidResponseDto()
        {
            OrderId = order.Id,
            OrderDate = order.OrderDate,
            AdvancePayment = order.AdvancePayment,
            DiscountAmount = order.DiscountAmount,
            TotalAmount = order.TotalAmount,
            OriginalAmount = order.OriginalAmount,
            RemainingAmount = order.RemainingAmount
        };
    }
}