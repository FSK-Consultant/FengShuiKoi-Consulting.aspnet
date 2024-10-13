using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Request.Verification;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.User;
using Feng_Shui_Koi.API.Payload.Response.Verification;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> Login(LoginRequest loginRequest);
        Task<CreateOtpResponse> SendOTP(string action, CreateOtpRequest otpRequest);
        Task<bool> VerifyOTP(CheckOtpRequest checkOtpRequest);
        Task<ChangePasswordResponse> ChangePassword(Guid Id, ChangePasswordRequest changePasswordRequest);
    }
}
