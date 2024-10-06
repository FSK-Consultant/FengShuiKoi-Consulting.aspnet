using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.PaymentPlan;
using Feng_Shui_Koi.API.Payload.Response.PaymentPlan;
using Feng_Shui_Koi.Domain.Models;
namespace Feng_Shui_Koi.API.Mappers
{
    public class PaymentPlanMapper : Profile
    {
        public PaymentPlanMapper()
        {
            CreateMap<CreatePaymentPlanRequest, PaymentPlan>();
            CreateMap<PaymentPlan, CreatePaymentPlanResponse>();
            CreateMap<PaymentPlan, GetPaymentPlanResponse>();
        }
    }
}
