using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.Payment;
using Feng_Shui_Koi.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Net.payOS.Types;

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
        public async Task<IActionResult> CreatePaymentLink([FromBody] CreatePaymentLinkRequest createPaymentLinkRequest)
        {
            var checkoutUrl = await _paymentService.CreatePaymentLink(createPaymentLinkRequest);
            return Ok(checkoutUrl);
        }

        //[HttpGet(ApiEndPointConstant.Payment.CanclePaymentEndpoint)]
        //[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        //public async Task<IActionResult> CanclePaymentLink([FromRoute] int code)
        //{
        //    var result = await _paymentService.CanclePaymentLink(code);
        //    return Ok(result);
        //}

        [HttpPost(ApiEndPointConstant.Payment.ConfirmWebhookEndpoint)]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> ConfirmWebhook([FromBody] ConfirmWebhookRequest confirmWebhookRequest)
        {
            var result = await _paymentService.ConfirmWebhook(confirmWebhookRequest);
            return Ok(result);
        }

        [HttpPost(ApiEndPointConstant.Payment.HandleWebhookEndpoint)]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<IActionResult> HandleWebhook([FromBody] WebhookType webhookType)
        {
            var result = await _paymentService.HandleWebhook(webhookType);
            return Ok(result);
        }
    }
}
