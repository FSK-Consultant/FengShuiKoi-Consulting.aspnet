using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.Consulting;
using Feng_Shui_Koi.API.Payload.Response.Consulting;
using Feng_Shui_Koi.Domain.Entites;

namespace Feng_Shui_Koi.API.Mappers
{
    public class ConsultingMapper : Profile
    {
        public ConsultingMapper()
        {
            CreateMap<CreateConsultingRequest, Consulting>();
            CreateMap<Consulting, ConsultingResponse>();
        }
    }
}
