using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.Pond;
using Feng_Shui_Koi.API.Payload.Response.Pond;
using Feng_Shui_Koi.Domain.Models;

namespace Feng_Shui_Koi.API.Mappers
{
    public class PondMapper : Profile
    {
        public PondMapper()
        {
            CreateMap<CreatePondRequest, Pond>()
                .ForMember(dest => dest.ItemType, opt => opt.MapFrom(src => new ItemType { Name = src.ItemType }));
            CreateMap<Pond, CreatePondResponse>();
            CreateMap<Pond, GetPondResponse>();
        }
    }
}
