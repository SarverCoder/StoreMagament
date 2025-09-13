using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Debts;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebtController : ControllerBase
    {
        private readonly IDebtService _debtService;

        public DebtController(IDebtService debtService)
        {
            _debtService = debtService;
        }

        [HttpGet("customer-debt/{storeId}")]
        public async Task<IActionResult> CustomerDebt(long storeId)
        {
            return Ok(await _debtService.GetCustomerDebtsAsync(storeId));
        }

        [HttpGet("order-transaction/{storeId}")]
        public async Task<IActionResult> OrderTransaction(long storeId)
        {
            return Ok(await _debtService.GetOrderTransactionsAsync(storeId));
        }

        [HttpGet("partner-debts/{storeId}")]
        public async Task<IActionResult> GetPartnerDebts([FromQuery] long storeId, [FromQuery] string language = "uz")
        {
            return Ok(await _debtService.GetPartnerDebtsAsync(storeId, language));
        }

        [HttpGet("output/{storeId}")]
        public async Task<IActionResult> GetAllPayments(long storeId, string language)
        {
            return Ok(await _debtService.GetPaymentAsync(storeId, language));
        }

        [HttpPost("paid-partner/{debtId}")]
        public async Task<IActionResult> PayDebt(long debtId, decimal amount)
        {
            return Ok(await _debtService.PayDebtAsync(debtId, amount));
        }

        [HttpPost("paid-fully")]
        public async Task<IActionResult> CloseDebt(long debtId)
        {
            return Ok(await _debtService.CloseDebtAsync(debtId));
        }

    }
}
