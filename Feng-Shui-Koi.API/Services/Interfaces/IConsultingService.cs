using Feng_Shui_Koi.API.Payload.Request.Consulting;
using Feng_Shui_Koi.API.Payload.Response.Consulting;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IConsultingService
    {
        Task<ConsultingResponse> CreateConsulting(CreateConsultingRequest createConsultingRequest);
        Task<ConsultingResponse> GetConsultingByFengShuiId(Guid id);
    }
}
