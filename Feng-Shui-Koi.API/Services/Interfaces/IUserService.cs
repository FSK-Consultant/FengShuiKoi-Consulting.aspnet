using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.User;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IUserService
    {
        Task<LoginResponse> LoginUser(LoginRequest loginRequest);
        Task<UserResponse> CreateUser(CreateUserRequest createUserRequest);
        Task<UserResponse> GetUserById(Guid id);

        Task<IPaginate<UserResponse>> GetUsers(int page, int size);
        Task<bool> UpdateUserInfo(Guid id, UpdateUserRequest updateUserRequest);
    }
}
