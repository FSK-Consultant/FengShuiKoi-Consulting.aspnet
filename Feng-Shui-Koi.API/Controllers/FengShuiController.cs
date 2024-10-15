using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Response.Consulting;
using Feng_Shui_Koi.API.Payload.Response.FengShui;
using Feng_Shui_Koi.API.Services.Implements;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;
namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class FengShuiController : BaseController<FengShuiController>
    {
        private readonly IFengShuiService _fengShuiService;
        private readonly IConsultingService _consultingService;
         

        public FengShuiController(ILogger<FengShuiController> logger, IFengShuiService fengShuiService, IConsultingService consultingService) : base(logger)
        {
            _fengShuiService = fengShuiService;
            _consultingService = consultingService;
           
        }

        [HttpGet(ApiEndPointConstant.FengShui.FengShuiElementEndpoint)]
        [ProducesResponseType(typeof(GetFengShuiResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> GetFengShui([FromRoute] Guid id)
        {
            var response = await _fengShuiService.GetFengShuiById(id);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.FengShui.FengShuiElementsEndpoint)]
        [ProducesResponseType(typeof(IPaginate<GetFengShuiResponse>), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> GetAllFengShui([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _fengShuiService.GetAllFengShui(page, size);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.FengShui.BirthInFengShuiEndpoint)]
        [ProducesResponseType(typeof(GetFengShuiResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFengShuiByBirthDate([FromQuery] DateOnly Birthdate)
        {
            var response = await _fengShuiService.GetFengShuiByBirthDate(Birthdate);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.FengShui.ConsultingsInFengShuiEndpoint)]
        [ProducesResponseType(typeof(ConsultingResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetConsultingByFengShuiId([FromRoute] Guid id,[FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _consultingService.GetConsultingsByFengShuiId(id, page, size);
            return Ok(response);
        }
    }
}
