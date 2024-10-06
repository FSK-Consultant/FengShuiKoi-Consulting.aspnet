using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Fish;
using Feng_Shui_Koi.API.Payload.Response.Fish;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]

    public class FishController : BaseController<FishController>
    {
        private readonly IFishService _fishService;

        public FishController(ILogger<FishController> logger, IFishService fishService) : base(logger)
        {
            _fishService = fishService;
        }


        [HttpPost(ApiEndPointConstant.Fish.FishesEndpoint)] //Đường dẫn url tạo cá
        [ProducesResponseType(typeof(FishResponse), StatusCodes.Status200OK)] //Trả về kiểu CreateFishResponse khi thành công
        [CustomAuthorize(RoleEnum.Admin)] //Xác thực quyền truy cập, chỉ admin mới tạo cá
        public async Task<IActionResult> CreateFish([FromForm] FishRequest createFishRequest)
        {
            var response = await _fishService.CreateFish(createFishRequest);
            if (response == null)
            {
                _logger.LogError($"Create new fish failed with {createFishRequest.Name}");
                return Problem($"{MessageConstant.FishMessage.CreateFishFailed}: {createFishRequest.Name}");
            }
            return CreatedAtAction(nameof(CreateFish), response);
        }


        [HttpGet(ApiEndPointConstant.Fish.FishEndpoint)]
        [ProducesResponseType(typeof(FishResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> GetFishById([FromRoute] Guid id)
        {
            var response = await _fishService.GetFishById(id);
            return Ok(response);
        }


        [HttpGet(ApiEndPointConstant.Fish.FishesEndpoint)]
        [ProducesResponseType(typeof(IPaginate<FishResponse>), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> GetFishes([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _fishService.GetFishes(page, size);
            return Ok(response);
        }


        [HttpPut(ApiEndPointConstant.Fish.UpdateInfoEndpoint)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> UpdateFishInfo([FromRoute] Guid id, [FromForm] FishRequest updateFishRequest)
        {
            var response = await _fishService.UpdateFishInfo(id, updateFishRequest);
            return Ok(response);
        }


        [HttpPut(ApiEndPointConstant.Fish.updateImgEndpoint)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> UpdateFishImage([FromRoute] Guid id, IFormFile imgFile)
        {
            var response = await _fishService.UpdateFishImage(id, imgFile);
            return Ok(response);
        }
    }
}
