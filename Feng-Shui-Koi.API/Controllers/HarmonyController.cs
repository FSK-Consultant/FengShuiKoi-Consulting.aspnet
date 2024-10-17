using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Harmony;
using Feng_Shui_Koi.API.Payload.Response.Harmony;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class HarmonyController : BaseController<HarmonyController>
    {
        private readonly IHarmonyService _harmonyService;

        public HarmonyController(ILogger<HarmonyController> logger, IHarmonyService harmonyService) : base(logger)
        {
            _harmonyService = harmonyService;
        }


        [HttpPost(ApiEndPointConstant.Harmony.HarmoniesEndpoint)]
        [ProducesResponseType(typeof(CreateHarmonyResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(Enums.RoleEnum.Admin)]
        public async Task<IActionResult> CreateHarmony([FromBody] CreateHarmonyRequest createHarmonyRequest)
        {
            var response = await _harmonyService.CreateHarmony(createHarmonyRequest);
            if(response == null)
            {
                _logger.LogError($"Signing new harmony point failed  with fishID: {createHarmonyRequest.FishId} and pondID {createHarmonyRequest.PondId}");
                return Problem($"{MessageConstant.HarmonyMessage.CreateHarmonyFailed}");
            }
            return CreatedAtAction(nameof(CreateHarmony), response);
        }

        [HttpGet(ApiEndPointConstant.Harmony.HarmoniesEndpoint)]
        [ProducesResponseType(typeof(GetHarmonyResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(Enums.RoleEnum.Admin)]
        public async Task<IActionResult> GetHarmonies([FromQuery] Guid fishId, [FromQuery] Guid pondId,  [FromRoute] int page =1, [FromRoute] int size = 10)
        {
            var response = await _harmonyService.GetHarmonies(fishId, pondId, page, size);
            return Ok(response);
        }

        //[HttpGet(ApiEndPointConstant.Harmony.HarmoniesEndpoint)]
        //[ProducesResponseType(typeof(GetHarmonyResponse), StatusCodes.Status200OK)]
        //[CustomAuthorize(Enums.RoleEnum.Admin, RoleEnum.User)]
        //public async Task<IActionResult> GetHarmony([FromQuery] Guid fishId, [FromQuery] Guid pondId)
        //{
        //        var harmonyResponse = await _harmonyService.GetHarmony(fishId, pondId);
        //        return Ok(harmonyResponse);
        //}

        [HttpDelete(ApiEndPointConstant.Harmony.HarmoniesEndpoint)]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [CustomAuthorize(Enums.RoleEnum.Admin)]
        public async Task<IActionResult> DeleteHarmonyById([FromRoute] Guid fishId, [FromRoute] Guid pondId)
        {
            var harmonyResponse = await _harmonyService.DeleteHarmonyById(fishId, pondId);
            return Ok(harmonyResponse);
        }

    }

}
