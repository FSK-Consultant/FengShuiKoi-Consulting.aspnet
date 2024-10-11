using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.Payment;
using Feng_Shui_Koi.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]

    public class PaymentController : BaseController<PaymentController>
    {
        private readonly IPaymentService _paymentService;
        public PaymentController(ILogger<PaymentController> logger, IPaymentService paymentService) : base(logger)
        {
            _paymentService = paymentService;
        }

        [HttpPost(ApiEndPointConstant.Payment.PaymentEndpoint)]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> Payment([FromBody] CreatePaymentLinkRequest createPaymentLinkRequest)
        {
            var checkoutUrl = await _paymentService.CheckOut(createPaymentLinkRequest);
            return Ok(checkoutUrl);
        }
    }
}
