using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models.Debts;
using StoreManagement.Application.Models.Payments;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class DebtService : IDebtService
{
    private readonly DatabaseContext _context;

    public DebtService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<List<OrderTransactionDto>> GetOrderTransactionsAsync(long storeId)
    {
        var transactions = await _context.Transactions
            .Include(t => t.Order)
            .ThenInclude(o => o.Customer)
            .Where(x => !x.Order.IsDeleted && x.Order.Status != OrderStatus.BekorQilindi && x.StoreId == storeId)
            .ToListAsync();

        var result = transactions.Select(t => new OrderTransactionDto
        {
            Id = t.Id,
            OrderId = t.OrderId,
            CustomerName = t.Order.Customer.CustomerName,
            Amount = t.Amount,
            Description = t.Description,
            PaymentDate = t.PaymentDate
        }).ToList();

        return result;
    }

    public async Task<List<CustomerDebtDto>> GetCustomerDebtsAsync(long storeId)
    {
        var debts = await _context.Orders
            .Where(o => o.RemainingAmount > 0 && o.StoreId == storeId && !o.IsDeleted && o.Status != OrderStatus.BekorQilindi)
            .Include(o => o.Customer)
            .ToListAsync();

        return debts.Select(o => new CustomerDebtDto
        {
            CustomerId = o.CustomerId,
            CustomerName = o.Customer.CustomerName,   // masalan
            DebtAmount = o.RemainingAmount,
            DateTime = o.OrderDate,
            Notes = o.Notes
        }).ToList();
    }

    public async Task<List<PartnerDebtDto>> GetPartnerDebtsAsync(long storeId, string language)
    {
        var debts = await _context.Debts
            .Include(x => x.Order)
            .Include(x => x.Product)
            .ThenInclude(x => x.Translations)
            .Where(x => x.StoreId == storeId
                            && !x.Order.IsDeleted            // order o‘chirilmagan
                            && x.Order.Status != OrderStatus.BekorQilindi)
            .AsSplitQuery()
            .AsNoTracking()
            .ToListAsync();

        var result = debts.Select(d => new PartnerDebtDto
        {
            Id = d.Id,
            PartnerName = d.Product.ProductBrandName, // brand
            OrderId = d.OrderId,
            Count = d.Count,
            ProductName = d.Product.Translations
                              .FirstOrDefault(t => t.Language == language)?.ProductName
                          ?? d.Product.Translations.FirstOrDefault()?.ProductName
                          ?? string.Empty,
            DebtAmount = d.DebtAmount,
            PaidAmount = d.PaidAmount,
            IsFullyPaid = d.IsFullyPaid,
            DateTime = d.CreateAt
        }).ToList();

        return result;

    }

    public async Task<bool> PayDebtAsync(long debtId, decimal amount)
    {
        var debt = await _context.Debts.FindAsync(debtId);
        if (debt == null)
            throw new NotFoundException("Debt not found");  

        // To‘lov yozuvi
        var payment = new Payment
        {
            DebtId = debt.Id,
            StoreId = debt.StoreId,
            Amount = amount,
            PaymentDate = DateTime.UtcNow,
            PaymentType = "paymentType",
            Description = "Partial paid"
        };

        debt.PaidAmount += amount;

        if (debt.PaidAmount >= debt.DebtAmount)
        {
            debt.PaidAmount = debt.DebtAmount;
            debt.IsFullyPaid = true;
        }

        _context.Debts.Update(debt);
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CloseDebtAsync(long debtId)
    {
        var debt = await _context.Debts.FindAsync(debtId);

        if (debt == null)
            throw new NotFoundException($"Debt not found {debtId}");

        var remaining = debt.DebtAmount - debt.PaidAmount;
        if (remaining <= 0) return false; // allaqachon yopilgan bo‘lsa

        // To‘liq yopishga yoziladigan Payment
        var payment = new Payment
        {
            DebtId = debt.Id,
            StoreId = debt.StoreId,
            Amount = remaining,
            PaymentDate = DateTime.UtcNow,
            PaymentType = "paymentType",
            Description = "Fully paid"
        };

        debt.PaidAmount = debt.DebtAmount;
        debt.IsFullyPaid = true;

        _context.Debts.Update(debt);
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<PaymentDto>> GetPaymentAsync(long storeId, string language)
    {
        var payments = await _context.Payments
            .Where(x => x.StoreId == storeId)
            .Include(x => x.Debt)
            .ThenInclude(x => x.Product)
            .ThenInclude(x => x.Translations)
            .AsSplitQuery()
            .AsNoTracking()
            .ToListAsync();

        var result = payments.Select(p => new PaymentDto
        {
            Id = p.Id,
            Amount = p.Amount,
            DebtId = p.DebtId,
            PaymentDate = p.PaymentDate, // yoki agar PaymentDate bo‘lsa, o‘shani ishlat
            BrandName = p.Debt.Product.ProductBrandName,
            ProductName = p.Debt.Product.Translations
                              .FirstOrDefault(t => t.Language == language)?.ProductName
                          ?? "Not translated"
        }).ToList();

        return result;

    }
}