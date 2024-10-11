using Feng_Shui_Koi.API.Payload.Request.Payment;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<string> CheckOut(CreatePaymentLinkRequest createPaymentLinkRequest);
    }
}
