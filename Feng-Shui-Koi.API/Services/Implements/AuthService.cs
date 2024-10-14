using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Utils;
using System.Linq.Expressions;
using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Repository.Interfaces;
using AutoMapper;
using Vonage;
using Vonage.Verify;
using Feng_Shui_Koi.API.Payload.Response.Verification;
using Feng_Shui_Koi.API.Payload.Request.Verification;
using Azure;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Response.User;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class AuthService : BaseService<AuthService> ,IAuthService
    {
        private VonageClient _vonageClient;

        public AuthService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<AuthService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, VonageClient vonageClient) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _vonageClient = vonageClient;
        }

        public async Task<LoginResponse> Login(LoginRequest loginRequest)
        {
            Expression<Func<User, bool>> searchFilter = p =>
               p.PhoneNumber.Equals(loginRequest.UserId) &&
               p.Password.Equals(PasswordUtil.HashPassword(loginRequest.Password));

            User user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: searchFilter);
            if (user == null) throw new BadHttpRequestException(MessageConstant.LoginMessage.InvalidUsernameOrPassword);
            LoginResponse loginResponse = new LoginResponse(user.Id, user.FullName, user.Status, user.UrlImg, user.Role);
            Tuple<string, Guid> guidClaim = new Tuple<string, Guid>("UserId", user.Id);
            var token = JwtUtil.GenerateJwtToken(user, guidClaim);
            loginResponse.AccessToken = token;
            return loginResponse;
        }

        public async Task<CreateOtpResponse> SendOTP(string action, CreateOtpRequest createOtpRequest)
        {
            try
            {
                if (string.IsNullOrEmpty(action)) throw new BadHttpRequestException(MessageConstant.AuthMessage.EmptyOTP);
                if (action.Equals("Register"))
                {
                    User user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: p => p.PhoneNumber.Equals(createOtpRequest.PhoneNumber));
                    if (user != null) throw new BadHttpRequestException(MessageConstant.UserMessage.PhoneNumberAlreadyExist);
                }
                var verifyRequest = new VerifyRequest()
                {
                    Brand = VerifyContant.BrandName,
                    Number = createOtpRequest.PhoneNumber,
                    SenderId = VerifyContant.SenderName,
                    PinExpiry = VerifyContant.PinExpiry,
                    CodeLength = VerifyContant.CodeLength,
                    WorkflowId = VerifyRequest.Workflow.SMS,
                    Lg = "en-us",
                    Country = "VN"
                };

                var response = await _vonageClient.VerifyClient.VerifyRequestAsync(verifyRequest);
                if (response == null) throw new Exception("Vontage Service has not response");
                if (!response.Status.Equals("0")) throw new Exception($"Failed to send OTP: {response.Status} - {response.ErrorText}");


                return new CreateOtpResponse
                {
                    RequestId = response.RequestId,
                    ExpiryTime = VerifyContant.PinExpiry
                };
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error while Send OTP - {Message} : ", e.Message);
                throw new Exception(MessageConstant.AuthMessage.SendOTPFailed);
            }   
        }

        public async Task<bool> VerifyOTP(CheckOtpRequest checkOtpRequest)
        {
            try
            {
                var request = new VerifyCheckRequest() { Code = checkOtpRequest.Otp , RequestId = checkOtpRequest.RequestId };
                var response = await _vonageClient.VerifyClient.VerifyCheckAsync(request);
                return response != null && response.Status.Equals("0");
            }catch(Exception e)
            {
                _logger.LogError(e, "Error while verifying OTP: {Message}", e.Message);
                throw new Exception(MessageConstant.AuthMessage.ProcessVerifyOTPFailed);
            }

        }

        public async Task<ChangePasswordResponse> ChangePassword(Guid Id, ChangePasswordRequest changePasswordRequest)
        {
            User user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: p => p.Password.Equals(PasswordUtil.HashPassword(changePasswordRequest.OldPassword)));
            if (user == null)
                throw new BadHttpRequestException(MessageConstant.UserMessage.InvalidOldPassword);
            if (changePasswordRequest.NewPassword.Equals(changePasswordRequest.OldPassword))
                throw new BadHttpRequestException(MessageConstant.UserMessage.SameOldPassword);
            if (!changePasswordRequest.NewPassword.Equals(changePasswordRequest.ConfirmPassword))
                throw new BadHttpRequestException(MessageConstant.UserMessage.PasswordsDoNotMatch);

            user.Password = PasswordUtil.HashPassword(changePasswordRequest.NewPassword);
            _unitOfWork.GetRepository<User>().UpdateAsync(user);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            const string complete = "Cập nhật mật khẩu thành công";
            if (isSuccessful)
            {
                return new ChangePasswordResponse("Password successfully updated");
            }
            else
            {
                throw new BadHttpRequestException(MessageConstant.UserMessage.UpdateUserInfoFailed);
            }
        }
    }
}
