using AutoMapper;
using Feng_Shui_Koi.API.Payload.Response.FengShui;

using Feng_Shui_Koi.Domain.Entites;

namespace Feng_Shui_Koi.API.Mappers
{
    public class FengShuiMapper : Profile
    {
        public FengShuiMapper()
        {
            CreateMap<FengShui, GetFengShuiResponse>();
        }
    }
}
