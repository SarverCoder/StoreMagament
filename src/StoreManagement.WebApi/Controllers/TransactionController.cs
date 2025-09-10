using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Click;
using StoreManagement.Application.Models.Transactions;
using StoreManagement.Application.Services;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TransactionController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private readonly IPaymentSystemService _paymentSystemService;
    private readonly ILogger<TransactionController> _logger;

    public TransactionController(
        ITransactionService transactionService,
        IPaymentSystemService paymentSystemService,
        ILogger<TransactionController> logger)
    {
        _transactionService = transactionService;
        _paymentSystemService = paymentSystemService;   
        _logger = logger;
    }

    [HttpPost("top-up")]
    public async Task<IActionResult> PaymentBalance(BalanceTopUpRequest request)
    {
        return Ok(await _transactionService.TransactionBalanceAsync(request));
    }

    [HttpGet("balance/{storeId}")]
    public async Task<IActionResult> GetBalance(long storeId)
    {
        return Ok(await _transactionService.GetStoreBalanceAsync(storeId));
    }

    [HttpGet("history/{storeId}")]
    public async Task<IActionResult> TransactionHistory(long storeId)
    {
        return Ok(await _transactionService.GetTransactionsAsync(storeId));
    }


    /// <summary>
    /// Click to'lov tizimi orqali oldindan tayyorlash
    /// </summary>
    [HttpPost("prepare")]
    public async Task<IActionResult> ClickPreparePaymentAsync([FromForm] ClickPrepareRequest request)
    {
        try
        {
            _logger.LogInformation("ClickPreparePaymentAsync called with Request: {@Request}", request);

            var response = await _paymentSystemService.ClickPreparePaymentAsync(request);

            if (response.error != 0)
            {
                _logger.LogWarning("Payment preparation failed. Response: {@Response}", response);
                return BadRequest(new { Success = false, Message = "Payment preparation failed", Data = response });
            }

            _logger.LogInformation("Payment prepared successfully. Response: {@Response}", response);
            return Ok(response);
        }
        catch (AppException ex)
        {
            _logger.LogError(ex, "CustomException occurred in ClickPreparePaymentAsync: {Message}", ex.Message);
            return BadRequest(new { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred in ClickPreparePaymentAsync");
            return StatusCode(500, new { Success = false, Message = "Internal server error", Details = ex.Message });
        }
    }

    /// <summary>
    /// Click to'lov tizimi orqali to‘lovni yakunlash
    /// </summary>
    [HttpPost("complete")]
    public async Task<IActionResult> ClickProcessCallbackAsync([FromForm] ClickCompleteRequest request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("ClickProcessCallbackAsync called with Request: {@Request}", request);

            var response = await _paymentSystemService.ClickProcessCallbackAsync(request, cancellationToken);

            if (response.error != 0)
            {
                _logger.LogWarning("Payment completion failed. Response: {@Response}", response);
                return BadRequest(new { Success = false, Message = "Payment completion failed", Data = response });
            }

            _logger.LogInformation("Payment completed successfully. Response: {@Response}", response);
            return Ok(response);
        }
        catch (AppException ex)
        {
            _logger.LogError(ex, "CustomException occurred in ClickProcessCallbackAsync: {Message}", ex.Message);
            return BadRequest(new { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred in ClickProcessCallbackAsync");
            return StatusCode(500, new { Success = false, Message = "Internal server error", Details = ex.Message });
        }
    }
}
