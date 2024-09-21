using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.User;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IUserService
    {
        Task<LoginResponse> Login(LoginRequest loginRequest);
        Task<CreateUserResponse> CreateUser(CreateUserRequest createUserRequest);
        Task<GetUserResponse> GetUserById(Guid id);
        Task<IPaginate<GetUserResponse>> GetUsers(int page, int size);
        Task<bool> UpdateUserInfo(Guid id, UpdateUserRequest updateUserRequest);
        Task<string> UpdateUserImage(Guid id, IFormFile imageFile);
    }
}
