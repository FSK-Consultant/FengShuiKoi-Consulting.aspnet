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

        // FromForm: Khi request có gửi file hình ảnh
        // FromRoute: Get by ID
        // FromQuerry: Get all

        //CreateHarmony =================================================================
        [HttpPost(ApiEndPointConstant.Harmony.HarmonyEndpoint)]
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

        //GetAllHarmonies =================================================================
        [HttpGet(ApiEndPointConstant.Harmony.HarmonyEndpoint)]
        [ProducesResponseType(typeof(GetHarmonyResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(Enums.RoleEnum.Admin)]
        public async Task<IActionResult> GetHarmonies([FromRoute] int page =1, [FromRoute] int size = 10)
        {
            var response = await _harmonyService.GetHarmonies(page, size);
            return Ok(response);
        }

        //GetHarmonyById =================================================================
        [HttpGet(ApiEndPointConstant.Harmony.HarmoniesEndpoint)]
        [ProducesResponseType(typeof(GetHarmonyResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetHarmonyById([FromRoute] Guid fishId, [FromRoute] Guid pondId)
        {
            _logger.LogInformation($"GetHarmonyById called with fishId: {fishId} and pondId: {pondId}");

                var harmonyResponse = await _harmonyService.GetHarmonyById(fishId, pondId);
                return Ok(harmonyResponse);
        }

        //DeleteHarmonyById ==============================================================
        [HttpDelete(ApiEndPointConstant.Harmony.HarmoniesEndpoint)]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        //[CustomAuthorize(Enums.RoleEnum.Admin)]
        public async Task<IActionResult> DeleteHarmonyById([FromRoute] Guid fishId, [FromRoute] Guid pondId)
        {
            _logger.LogInformation($"DeleteHarmonyById called with fishId: {fishId} and pondId: {pondId}");

            var harmonyResponse = await _harmonyService.DeleteHarmonyById(fishId, pondId);
            return Ok(harmonyResponse);
        }

    }

}
