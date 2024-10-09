using Feng_Shui_Koi.Domain.Models;
using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.Element;
using Feng_Shui_Koi.API.Payload.Response.Element;
namespace Feng_Shui_Koi.API.Mappers
{
    public class ElementMapper : Profile
    {
        public ElementMapper()
        {
            CreateMap<ElementRequest, ElementRespond>();
        }
    }
}
