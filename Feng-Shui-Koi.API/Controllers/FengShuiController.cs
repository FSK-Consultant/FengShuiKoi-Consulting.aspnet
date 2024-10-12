using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.FengShui;
using Feng_Shui_Koi.API.Payload.Response.Element;
using Feng_Shui_Koi.API.Payload.Response.FengShui;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;
using Feng_Shui_Koi.API.Payload.Request.Element;
namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class FengShuiController : BaseController<FengShuiController>
    {
        private readonly IFengShuiService _fengShuiService;
         

        public FengShuiController(ILogger<FengShuiController> logger, IFengShuiService fengShuiService) : base(logger)
        {
            _fengShuiService = fengShuiService;
           
        }

        [HttpGet(ApiEndPointConstant.FengShui.FengShuiElementEndpoint)]
        [ProducesResponseType(typeof(GetFengShuiResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(Enums.RoleEnum.Admin)]
        public async Task<IActionResult> GetFengShuiByElement([FromRoute] Guid Id)
        {
            //var response = await _fengShuiService.GetFengShuiByElement(Element);
            var response = await _fengShuiService.GetFengShuiById(Id);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.FengShui.FengShuiEndpoint)]
        [ProducesResponseType(typeof(IPaginate<GetFengShuiResponse>), StatusCodes.Status200OK)]
        [CustomAuthorize(Enums.RoleEnum.Admin)]
        public async Task<IActionResult> GetAllFengShui([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _fengShuiService.GetAllFengShui(page, size);
            return Ok(response);
        }
        [HttpGet(ApiEndPointConstant.FengShui.ElementEndpoint)]
        [ProducesResponseType(typeof(ElementRespond), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetElementByBirthDate([FromQuery] DateOnly Birthdate)
        {
            var response = await _fengShuiService.GetElementByBirthDate(Birthdate);
            return Ok(response);
        }
    }
}
