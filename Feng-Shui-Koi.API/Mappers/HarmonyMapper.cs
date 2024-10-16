using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.Harmony;
using Feng_Shui_Koi.API.Payload.Response.Harmony;
using Feng_Shui_Koi.Domain.Entites;

namespace Feng_Shui_Koi.API.Mappers
{
    public class HarmonyMapper : Profile
    {
        public HarmonyMapper()
        {
            CreateMap<CreateHarmonyRequest, Harmony>();
            CreateMap<Harmony, CreateHarmonyResponse>();
            CreateMap<Harmony, GetHarmonyResponse>();
        }
    }
}
