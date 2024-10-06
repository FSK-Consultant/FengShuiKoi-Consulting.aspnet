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
    [Route("api/[controller]")]
    public class HarmonyController : BaseController<HarmonyController>
    {
        private readonly IHarmonyService _harmonyService;

        public HarmonyController(ILogger<HarmonyController> logger, IHarmonyService harmonyService) : base(logger)
        {
            _harmonyService = harmonyService;
        }

        [HttpPost(ApiEndPointConstant.Harmony.HarmonyEndpoint)]
        [ProducesResponseType(typeof(CreateHarmonyResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> CreateHarmony([FromForm] CreateHarmonyRequest createHarmonyRequest)
        {
            var response = await _harmonyService.CreateHarmony(createHarmonyRequest);
            if(response == null)
            {
                _logger.LogError($"Signing new harmony point failed  with fishID: {createHarmonyRequest.FishId} and pondID {createHarmonyRequest.PondId}");
                return Problem($"{MessageConstant.HarmonyMessage.CreateHarmonyFailed}");
            }
            return CreatedAtAction(nameof(CreateHarmony), response);
        }
    }

}
