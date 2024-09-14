using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class UserController : BaseController<UserController>
    {
        private readonly IUserService _userService;
        public UserController(ILogger<UserController> logger, IUserService userService) : base(logger)
        {
            _userService = userService;
        }

        [HttpPost(ApiEndPointConstant.User.UserLoginEnpoint)]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginUser([FromBody] LoginRequest loginRequest)
        {
            var response = await _userService.LoginUser(loginRequest);
            return Ok(response);
        }
    }
}
