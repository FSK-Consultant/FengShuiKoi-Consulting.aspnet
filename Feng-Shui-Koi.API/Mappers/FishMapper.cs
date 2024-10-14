using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.Fish;
using Feng_Shui_Koi.API.Payload.Response.Fish;
using Feng_Shui_Koi.Domain.Entites;

namespace Feng_Shui_Koi.API.Mappers
{
    public class FishMapper : Profile
    {
        public FishMapper()
        {
            CreateMap<CreateFishRequest, Fish>();
            CreateMap<Fish, FishResponse>();
        }
    }
}
