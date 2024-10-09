using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Element;
using Feng_Shui_Koi.API.Payload.Response.Element;
using Feng_Shui_Koi.API.Payload.Response.User;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]

    public class ElementController : BaseController<ElementController>
    {
        private readonly IElementService _elementService;

        public ElementController(ILogger<ElementController> logger,IElementService elementService) : base(logger)
        {
            _elementService = elementService;
        }
        [HttpGet(ApiEndPointConstant.Element.ElementEndpoint)]
        [ProducesResponseType(typeof(ElementRespond), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetElementByBirthDate([FromBody] DateOnly Birthdate)
        {
            var response = await _elementService.GetElementByBirthDate(Birthdate);
            return Ok(response);
        }
    }
}
