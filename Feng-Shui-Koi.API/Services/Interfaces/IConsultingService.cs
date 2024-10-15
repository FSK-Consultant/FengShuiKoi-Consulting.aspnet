using Feng_Shui_Koi.API.Payload.Request.Consulting;
using Feng_Shui_Koi.API.Payload.Response.Consulting;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IConsultingService
    {
        Task<ConsultingResponse> CreateConsulting(CreateConsultingRequest createConsultingRequest);
        Task<IPaginate<ConsultingResponse>> GetConsultingsByFengShuiId(Guid id, int page, int size);
    }
}
