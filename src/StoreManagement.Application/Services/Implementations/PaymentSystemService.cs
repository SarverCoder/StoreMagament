using Microsoft.Extensions.Options;
using StoreManagement.Application.Models.Click;
using StoreManagement.Application.Options;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Enums;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace StoreManagement.Application.Services.Implementations;

public class PaymentSystemService : IPaymentSystemService
{
    private readonly HttpClient _httpClient;
    private readonly DatabaseContext _context;
    private readonly ClickPaymentSettings _option;

    public PaymentSystemService(
        HttpClient httpClient,
        DatabaseContext context,
        IOptions<ClickPaymentSettings> option)
    {
        _httpClient = httpClient;
        _context = context;
        _option = option.Value;
    }

    public async Task<ClickPrepareResponse> ClickPreparePaymentAsync(ClickPrepareRequest request)
    {
        // Validate MD5 hash
        var secretKey = _option.Key;
        var generatedHash = GenerateMd5Hash($"{request.click_trans_id}" +
                                            $"{request.service_id}" +
                                            $"{secretKey}" +
                                            $"{request.merchant_trans_id}" +
                                            $"{request.amount}" +
                                            $"{request.action}" +
                                            $"{request.sign_time}");

        if (generatedHash != request.sign_string)
        {
            return new ClickPrepareResponse
            {
                error = -1,
                error_note = "Invalid MD5 hash"
            };
        }

        // Check if order exists
        var transaction = await _context.BalanceTransactions.Include(x => x.Store)
            .FirstOrDefaultAsync(x => x.Id == request.merchant_trans_id);

        if (transaction == null || transaction.Amount != request.amount)
        {
            return new ClickPrepareResponse
            {
                error = -1,
                error_note = "Transaction not found or amount mismatch"
            };
        }

        return new ClickPrepareResponse
        {
            error = 0,
            error_note = "Success",
            click_trans_id = request.click_trans_id
        };
    }

    public async Task<ClickCompleteResponse> ClickProcessCallbackAsync(ClickCompleteRequest request, CancellationToken cancellationToken)
    {
        // Validate MD5 hash
        var secretKey = _option.Key;
        var generatedHash = GenerateMd5Hash($"{request.click_trans_id}" +
                                            $"{request.service_id}{secretKey}" +
                                            $"{request.merchant_trans_id}" +
                                            $"{request.amount}" +
                                            $"{request.action}" +
                                            $"{request.sign_time}");

        if (generatedHash != request.sign_string)
        {
            return new ClickCompleteResponse
            {
                error = -1,
                error_note = "Invalid MD5 hash"
            };
        }

        // Process payment based on error code
        var transaction = await _context.BalanceTransactions
            .Include(x => x.Store)
            .FirstOrDefaultAsync(x => x.Id == request.merchant_trans_id, cancellationToken: cancellationToken);

        if (transaction == null)
        {
            return new ClickCompleteResponse
            {
                error = -1,
                error_note = "Transaction not found"
            };
        }

        if (request.error == 0)
        {
            transaction.Status = TransactionStatus.Success;
            transaction.Description = "Click payment success";
            transaction.Store.Balance += transaction.Amount;
        }
        else
        {
            transaction.Status = TransactionStatus.Failed;
            transaction.Description = $"Click payment failed. Error: {request.error}";
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new ClickCompleteResponse
        {
            error = 0,
            error_note = "Success"
        };
    }

    public async Task<string> GenerateClickPaymentUrlAsync(UrlGeneratorModel request)
    {
        var secretKey = _option.Key;
        var signString = GenerateMd5Hash($"{request.service_id}" +
                                         $"{secretKey}" +
                                         $"{request.transaction_param}" +
                                         $"{request.amount}" +
                                         $"{request.merchant_id}");

        return $"https://my.click.uz/services/pay?service_id={request.service_id}&merchant_id={request.merchant_id}&amount={request.amount}&transaction_param={request.transaction_param}";
    }

    private string GenerateMd5Hash(string input)
    {
        using var md5 = MD5.Create();
        var inputBytes = Encoding.UTF8.GetBytes(input);
        var hashBytes = md5.ComputeHash(inputBytes);
        return Convert.ToHexString(hashBytes).ToLower();
    }
}