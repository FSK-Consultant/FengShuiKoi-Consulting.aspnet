using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Transaction;
using Feng_Shui_Koi.API.Payload.Response.Transaction;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class TransactionController : BaseController<TransactionController>
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ILogger<TransactionController> logger, ITransactionService transactionService) : base(logger)
        {
            _transactionService = transactionService;
        }

        [HttpPost(ApiEndPointConstant.Transaction.TransactionsEndpoint)]
        [ProducesResponseType(typeof(CreateTransactionResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionRequest createTransactionRequest)
        {
            var response = await _transactionService.CreateTransaction(createTransactionRequest);
            if (response == null)
            {
                _logger.LogError($"Failed to create new transaction with description: {createTransactionRequest.Description}");
                return Problem($"{MessageConstant.TransactionMessage.CreateTransactionFailed}");
            }
            return CreatedAtAction(nameof(CreateTransaction), response);
        }

        [HttpGet(ApiEndPointConstant.Transaction.TransactionEndpoint)]
        [ProducesResponseType(typeof(CreateTransactionResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> GetTransactionById(Guid id)
        {
            var response = await _transactionService.GetTransactionById(id);
            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.Transaction.TransactionsEndpoint)]
        [ProducesResponseType(typeof(IPaginate<CreateTransactionResponse>), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> GetTransactions([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _transactionService.GetTransactions(page, size);
            return Ok(response);
        }
        [HttpGet(ApiEndPointConstant.Transaction.TransactionReportDailyEndpoint)]
        [ProducesResponseType(typeof(TransactionReportByWeekResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> GetTransactionReportByDateRange([FromQuery] DateOnly startDate, [FromQuery] DateOnly endDate)
        {
            var response = await _transactionService.GetTransactionReportByDateRange(startDate, endDate);
            return Ok(response);
        }
        [HttpGet(ApiEndPointConstant.Transaction.TransactionReportWeekyEndpoint)]
        [ProducesResponseType(typeof(TransactionReportByWeekResponse), StatusCodes.Status200OK)]
       // [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> GetTransactionReportByWeeks()
        {
            var response = await _transactionService.GetTransactionReportByWeeks();
            return Ok(response);
        }
    }
}
