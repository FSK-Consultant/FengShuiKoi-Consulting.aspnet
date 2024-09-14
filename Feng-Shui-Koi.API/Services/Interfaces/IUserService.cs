using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Response;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IUserService
    {
        Task<LoginResponse> LoginUser(LoginRequest loginRequest);

    }
}
