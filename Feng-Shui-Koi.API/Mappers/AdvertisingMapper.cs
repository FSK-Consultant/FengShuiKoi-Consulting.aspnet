using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.Advertising;
using Feng_Shui_Koi.API.Payload.Response.Advertising;
using Feng_Shui_Koi.Domain.Models;

namespace Feng_Shui_Koi.API.Mappers
{
    public class AdvertisingMapper : Profile
    {
        public AdvertisingMapper()
        {
            CreateMap<CreateAdvertisingRequest, Transaction>();
            CreateMap<Transaction, CreateAdvertisingResponse>();
            CreateMap<Transaction, GetAdvertisingResponse>();
        }
    }
}
