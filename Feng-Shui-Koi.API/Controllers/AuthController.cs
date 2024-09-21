using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class AuthController : BaseController<AuthController>
    {
        private readonly IUserService _userService;
        public AuthController(ILogger<AuthController> logger, IUserService userService) : base(logger)
        {
            _userService = userService;
        }


        [HttpPost(ApiEndPointConstant.Authentication.Login)]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginUser([FromBody] LoginRequest loginRequest)
        {
            var response = await _userService.Login(loginRequest);
            return Ok(response);
        }
    }
}
