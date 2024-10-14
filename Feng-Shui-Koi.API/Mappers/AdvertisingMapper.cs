using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.Advertising;
using Feng_Shui_Koi.API.Payload.Response.Advertising;
using Feng_Shui_Koi.Domain.Entites;

namespace Feng_Shui_Koi.API.Mappers
{
    public class AdvertisingMapper : Profile
    {
        public AdvertisingMapper()
        {
            CreateMap<CreateAdvertisingRequest, Advertising>();
            CreateMap<Advertising, CreateAdvertisingResponse>();
            CreateMap<Advertising, GetAdvertisingResponse>();
        }
    }
}
