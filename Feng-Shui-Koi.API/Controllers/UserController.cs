using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Response.Advertising;
using Feng_Shui_Koi.API.Payload.Response.Blog;
using Feng_Shui_Koi.API.Payload.Response.User;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class UserController : BaseController<UserController>
    {
        private readonly IUserService _userService;
        private readonly IBlogService _blogService;
        private readonly IAdvertisingService _advertisingService;
        public UserController(ILogger<UserController> logger, IUserService userService, IBlogService blogService, IAdvertisingService advertisingService) : base(logger)
        {
            _userService = userService;
            _blogService = blogService;
            _advertisingService = advertisingService;
        }

        [HttpPost(ApiEndPointConstant.User.UsersEndpoint)]
        [ProducesResponseType(typeof(CreateUserResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest createUserRequest)
        {
            var response = await _userService.CreateUser(createUserRequest);
            if (response == null)
            {
                _logger.LogError($"Create new user failed with {createUserRequest.PhoneNumber}");
                return Problem($"{MessageConstant.UserMessage.CreateUserFailed}: {createUserRequest.PhoneNumber}");
            }
            return CreatedAtAction(nameof(CreateUser), response);
        }

        [HttpGet(ApiEndPointConstant.User.UserEndpoint)]
        [ProducesResponseType(typeof(GetUserResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUserById([FromRoute] Guid id)
        {
            var response = await _userService.GetUserById(id);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.User.UsersEndpoint)]
        [ProducesResponseType(typeof(IPaginate<GetUserResponse>), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> GetUsers([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _userService.GetUsers(page, size);
            return Ok(response);
        }

        [HttpPut(ApiEndPointConstant.User.UpdateInfoEndpoint)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> UpdateUserInfo([FromRoute] Guid id, [FromBody] UpdateUserRequest updateUserRequest)
        {
            var response = await _userService.UpdateUserInfo(id, updateUserRequest);
            if (response == false)
            {
                _logger.LogError($"Update user info failed with userId: {id}");
                return Problem($"{MessageConstant.UserMessage.UpdateUserInfoFailed}");
            }
            return Ok(response);    
        }

        [HttpPut(ApiEndPointConstant.User.UpdateImgEndPoint)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> UpdateUserImage([FromRoute] Guid id, IFormFile imgFile)
        {
            var response = await _userService.UpdateUserImage(id, imgFile);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.User.BlogsOfUserEndPoint)]
        [ProducesResponseType(typeof(IPaginate<GetBlogResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBlogsByUserId([FromQuery] string? status, [FromRoute] Guid id, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _blogService.GetBlogsByUserId(status, id, page, size);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.User.AdvertisingOfUserEndPoint)]
        [ProducesResponseType(typeof(IPaginate<GetAdvertisingResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAdvertisingByUserId([FromQuery] string? status, [FromRoute] Guid id, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _advertisingService.GetAdvertisingByUserId(status, id, page, size);
            return Ok(response);
        }

        [HttpPut(ApiEndPointConstant.User.DeactivateUserEndpoint)]
        [ProducesResponseType(typeof(GetUserResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeactivateUser ([FromRoute] Guid id)
        {
            var response = await _userService.DeactivateUser(id);
            return Ok(response);
        }
    }
}
