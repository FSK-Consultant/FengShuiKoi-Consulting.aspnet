using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Blog;
using Feng_Shui_Koi.API.Payload.Request.Consulting;
using Feng_Shui_Koi.API.Payload.Response.Blog;
using Feng_Shui_Koi.API.Payload.Response.Consulting;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]

    public class ConsultingController : BaseController<ConsultingController>
    {
        private readonly IConsultingService _consultingService;
        public ConsultingController(ILogger<ConsultingController> logger, IConsultingService consultingService) : base(logger)
        {
            _consultingService = consultingService;
        }

        [HttpPost(ApiEndPointConstant.Consulting.ConsultingsEndpoint)]
        [ProducesResponseType(typeof(ConsultingResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> CreateConsulting([FromBody] CreateConsultingRequest createConsultingRequest)
        {
            var response = await _consultingService.CreateConsulting(createConsultingRequest);
            if (response == null)
            {
                _logger.LogError($"Create new consulting failed");
                return Problem($"{MessageConstant.ConsultingMessage.CreateConsultingFailed}");
            }
            return CreatedAtAction(nameof(CreateConsulting), response);
        }

        [HttpGet(ApiEndPointConstant.Consulting.ConsultingsEndpoint)]
        [ProducesResponseType(typeof(ConsultingResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetConsultingByFengShuiId([FromQuery] Guid fengShuiId)
        {
            var response = await _consultingService.GetConsultingByFengShuiId(fengShuiId);
            return Ok(response);
        }
    }
}
