using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.FengShui;
using Feng_Shui_Koi.API.Payload.Response.FengShui;
using Feng_Shui_Koi.Domain.Models;

namespace Feng_Shui_Koi.API.Mappers
{
    public class FengShuiMapper : Profile
    {
        public FengShuiMapper()
        {
            CreateMap<GetFengShuiRequest, FengShui>();
            CreateMap<FengShui, GetFengShuiResponse>();
        }
    }
}
