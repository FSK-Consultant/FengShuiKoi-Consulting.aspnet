using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.PaymentPlan;
using Feng_Shui_Koi.API.Payload.Response.PaymentPlan;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class PaymentPlanController : BaseController<PaymentPlanController>
    {
        private readonly IPaymentPlanService _paymentPlanService;

        public PaymentPlanController(ILogger<PaymentPlanController> logger, IPaymentPlanService paymentPlanService) : base(logger)
        {
            _paymentPlanService = paymentPlanService;
        }

        [HttpPost(ApiEndPointConstant.PaymentPlan.PaymentPlansEndpoint)]
        [ProducesResponseType(typeof(PaymentPlanResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> CreatePaymentPlan([FromBody] CreatePaymentPlanRequest createPaymentPlanRequest)
        {
            var response = await _paymentPlanService.CreatePaymentPlan(createPaymentPlanRequest);
            if (response == null)
            {
                _logger.LogError($"Failed to create PaymentPlan with Amount: {createPaymentPlanRequest.Amount}");
                return Problem($"{MessageConstant.PaymentPlanMessage.CreatePaymentPlanFailed}: {createPaymentPlanRequest.Amount}");
            }
            return CreatedAtAction(nameof(CreatePaymentPlan), response);
        }

        [HttpGet(ApiEndPointConstant.PaymentPlan.PaymentPlanEndpoint)]
        [ProducesResponseType(typeof(PaymentPlanResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> GetPaymentPlanById([FromRoute] Guid id)
        {
            var response = await _paymentPlanService.GetPaymentPlanById(id);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.PaymentPlan.PaymentPlansEndpoint)]
        [ProducesResponseType(typeof(IPaginate<PaymentPlanResponse>), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> GetPaymentPlans([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _paymentPlanService.GetPaymentPlans(page, size);
            return Ok(response);
        }

        [HttpPut(ApiEndPointConstant.PaymentPlan.UpdatePaymentPlanEndpoint)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> UpdatePaymentPlan([FromRoute] Guid id, [FromBody] UpdatePaymentPlanRequest updatePaymentPlanRequest)
        {
            var response = await _paymentPlanService.UpdatePaymentPlan(id, updatePaymentPlanRequest);
            if (response == false)
            {
                _logger.LogError($"Update PaymentPlan failed with PaymentPlanId: {id}");
                return Problem($"{MessageConstant.PaymentPlanMessage.UpdatePaymentPlanFailed}");
            }
            return Ok(response);
        }
    }
}
