using Feng_Shui_Koi.API.Payload.Request.Payment;
using Net.payOS.Types;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<string> CreatePaymentLink(CreatePaymentLinkRequest createPaymentLinkRequest);
        Task<bool> CanclePaymentLink(int orderCode);
        Task<string> ConfirmWebhook(ConfirmWebhookRequest confirmWebhookRequest);

        Task<bool> HandleWebhook(WebhookType webhookType);
    }
}
