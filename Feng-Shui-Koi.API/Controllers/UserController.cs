using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.User;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Paginate;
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

        [HttpPost(ApiEndPointConstant.User.UsersEndpoint)]
        [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest createUserRequest)
        {
            var response = await _userService.CreateUser(createUserRequest);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.User.UserEndpoint)]
        [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.admin, RoleEnum.user)]
        public async Task<IActionResult> GetUserById([FromRoute] Guid id)
        {
            var response = await _userService.GetUserById(id);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.User.UsersEndpoint)]
        [ProducesResponseType(typeof(IPaginate<UserResponse>), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.admin)]
        public async Task<IActionResult> GetUsers([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _userService.GetUsers(page, size);
            return Ok(response);
        }

        [HttpPut(ApiEndPointConstant.User.UserEndpoint)]
        [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.admin, RoleEnum.user)]
        public async Task<IActionResult> UpdateUserInfo([FromRoute] Guid id, [FromBody] UpdateUserRequest updateUserRequest)
        {
            var response = await _userService.UpdateUserInfo(id, updateUserRequest);
            return Ok(response);
        }
        
        
    }
}
