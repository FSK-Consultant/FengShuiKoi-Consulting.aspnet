using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Response.User;
using Vonage.Users;

namespace Feng_Shui_Koi.API.Mappers
{
    public class AuthMapper : Profile
    {
        public AuthMapper()
        {
            CreateMap<ChangePasswordRequest, User>();
            CreateMap<User, ChangePasswordResponse>();
        }
    }
}
