using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Advertising;
using Feng_Shui_Koi.API.Payload.Request.Blog;
using Feng_Shui_Koi.API.Payload.Response.Advertising;
using Feng_Shui_Koi.API.Services.Implements;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class AdvertisingController : BaseController<AdvertisingController>
    {
        private readonly IAdvertisingService _advertisingService;
        public AdvertisingController(ILogger<AdvertisingController> logger, IAdvertisingService advertisingService) : base(logger)
        {
            _advertisingService = advertisingService;
        }

        [HttpPost(ApiEndPointConstant.Advertising.AdvertisingsEndpoint)]
        [ProducesResponseType(typeof(CreateAdvertisingResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> CreateAdvertising([FromForm] CreateAdvertisingRequest createAdvertisingRequest)
        {
            var response = await _advertisingService.CreateAdvertising(createAdvertisingRequest);
            if (response == null)
            {
                _logger.LogError($"Create new advertising failed with userId:  {createAdvertisingRequest.UserId}");
                return Problem($"{MessageConstant.BlogMessage.CreateBlogFailed}");
            }
            return CreatedAtAction(nameof(CreateAdvertising), response);
        }

        [HttpGet(ApiEndPointConstant.Advertising.AdvertisingEndpoint)]
        [ProducesResponseType(typeof(GetAdvertisingResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAdvertisingById([FromRoute] Guid id)
        {
            var response = await _advertisingService.GetAdvertisingById(id);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.Advertising.AdvertisingsEndpoint)]
        [ProducesResponseType(typeof(IPaginate<GetAdvertisingResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAdvertisings([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _advertisingService.GetAdvertisings(status, page, size);
            return Ok(response);
        }

        [HttpPut(ApiEndPointConstant.Advertising.AdvertisingStatusEndpoint)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> UpdateAdvertisingStatus([FromRoute] Guid id, [FromBody] UpdateAdvertisingRequest updateAdvertisingRequest)
        {
            var response = await _advertisingService.UpdateAdvertisingStatus(id, updateAdvertisingRequest);
            if (response == false)
            {
                _logger.LogError($"Update advertising status failed with advertisingId: {id}");
                return Problem($"{MessageConstant.AdvertisingMessage.UpdateAdvertisingFailed}");
            }
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.Advertising.AdvertisingDailyReport)]
        [ProducesResponseType(typeof(AdvertisingReport), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> GetDailyReport([FromQuery] DateOnly date)
        {
            var response = await _advertisingService.GetDailyReport(date);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.Advertising.AdvertisingRangeReport)]
        [ProducesResponseType(typeof(AdvertisingReport), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> GetCombinedRangeReport([FromQuery] DateOnly startDate, [FromQuery] DateOnly endDate)
        {
            var response = await _advertisingService.CombinedRangeReport(startDate, endDate);
            return Ok(response);
        }
    }
}
