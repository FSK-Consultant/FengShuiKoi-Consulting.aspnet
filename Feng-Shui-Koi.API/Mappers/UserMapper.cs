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
            CreateMap<CreateUserRequest, User>();
            CreateMap<User, CreateUserResponse>();
            CreateMap<User, GetUserResponse>();
        }
    }
}
