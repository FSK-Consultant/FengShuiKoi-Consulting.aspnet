using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Response.User;
using Feng_Shui_Koi.Domain.Models;

namespace Feng_Shui_Koi.API.Mappers
{
    public class UserMapper : Profile
    {
        public UserMapper()
        {
            CreateMap<CreateUserRequest, User>()
                       .ForMember(dest => dest.Birthdate, opt => opt.MapFrom(src => DateOnly.Parse(src.BirthDate)));
            CreateMap<User, CreateUserResponse>();
            CreateMap<User, GetUserResponse>()
                       .ForMember(dest => dest.Birthdate, opt => opt.MapFrom(src => src.Birthdate.ToString()));
        }
    }
}
