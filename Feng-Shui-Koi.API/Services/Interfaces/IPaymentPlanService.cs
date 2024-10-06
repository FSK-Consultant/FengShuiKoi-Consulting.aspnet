using Feng_Shui_Koi.API.Payload.Request.PaymentPlan;
using Feng_Shui_Koi.API.Payload.Response.PaymentPlan;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IPaymentPlanService
    {
        Task<PaymentPlanResponse> CreatePaymentPlan(CreatePaymentPlanRequest request);
        Task<PaymentPlanResponse> GetPaymentPlanById(Guid id);
        Task<IPaginate<PaymentPlanResponse>> GetPaymentPlans(int page, int size);
        Task<bool> UpdatePaymentPlan(Guid id, UpdatePaymentPlanRequest request);
    }

}
