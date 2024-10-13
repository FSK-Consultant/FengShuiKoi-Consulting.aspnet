using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Request.Verification;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.User;
using Feng_Shui_Koi.API.Payload.Response.Verification;
using Feng_Shui_Koi.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class AuthController : BaseController<AuthController>
    {
        private readonly IAuthService _authService;

        public AuthController(ILogger<AuthController> logger, IAuthService authService) : base(logger)
        {
            _authService = authService;
        }


        [HttpPost(ApiEndPointConstant.Authentication.Login)]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginUser([FromBody] LoginRequest loginRequest)
        {
            var response = await _authService.Login(loginRequest);
            return Ok(response);
        }

        [HttpPost(ApiEndPointConstant.Authentication.SendOtpEndpoint)]
        [ProducesResponseType(typeof(CreateOtpResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> SendOTP([FromBody] CreateOtpRequest otpRequest, [FromQuery] string action = "register")
        {
            var response = await _authService.SendOTP(action, otpRequest);
            return Ok(response);
        }

        [HttpPost(ApiEndPointConstant.Authentication.ChangePassword)]
        [ProducesResponseType(typeof(ChangePasswordResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> ChangePassword([FromRoute] Guid Id, [FromBody] ChangePasswordRequest changePasswordRequest)
        {
            var response = await _authService.ChangePassword(Id, changePasswordRequest);
            return Ok(response);
        }

    }
}
