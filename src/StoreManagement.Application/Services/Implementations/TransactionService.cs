using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StoreManagement.Application.Models.Click;
using StoreManagement.Application.Models.Transactions;
using StoreManagement.Application.Options;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class TransactionService : ITransactionService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly IPaymentSystemService _paymentSystemService;
    private readonly ClickPaymentSettings _options;
    public TransactionService(
        DatabaseContext context,
        IMapper mapper, 
        IPaymentSystemService paymentSystemService,
        IOptions<ClickPaymentSettings> options)
    {
        _context = context;
        _mapper = mapper;
        _paymentSystemService = paymentSystemService;
        _options = options.Value;
    }

    public async Task<BalanceInfoDto> GetStoreBalanceAsync(long storeId)
    {
        var store = await _context.Stores
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == storeId);

        if (store == null)
            throw new NotFoundException("Store not found");

        return new BalanceInfoDto
        {
            Balance = store.Balance,
            RemainingFreeSms = store.RemainingFreeSms,
            RemainingPaidSms = store.RemainingPaidSms
        };
    }

    public async Task<string> TransactionBalanceAsync(BalanceTopUpRequest request)
    {
        var store = await _context.Stores
            .FirstOrDefaultAsync(s => s.Id == request.StoreId);

        if (store == null)
            throw new NotFoundException("Store not found");

        if (request.Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero");

        if (request.PaymentMethod != PaymentMethod.Click)
            throw new ServiceUnavailableException("Hozircha faqat Click orqali to'lov qo'llab-quvvatlanadi");


        // ✅ Transaction yozib qo‘yish
        var transaction = new BalanceTransaction
        {
            StoreId = store.Id,
            Amount = request.Amount,
            PaymentMethod = request.PaymentMethod,
            Status = TransactionStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.BalanceTransactions.Add(transaction);
        await _context.SaveChangesAsync();

        var UrlModel = new UrlGeneratorModel
        {
            merchant_id = _options.Merchant_Id,
            service_id = _options.Service_Id,
            transaction_param = transaction.Id,
            amount = request.Amount,
        };

        var url = await _paymentSystemService.GenerateClickPaymentUrlAsync(UrlModel);

        return url;
    }

    public async Task<List<TransactionDto>> GetTransactionsAsync(long storeId)
    {
        var transactions = await _context.BalanceTransactions
            .Where(x => x.StoreId == storeId)
            .ToListAsync();

        var result = _mapper.Map<List<TransactionDto>>(transactions);

        return result;
    }
}