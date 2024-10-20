using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Pond;
using Feng_Shui_Koi.API.Payload.Response.Pond;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class PondController : BaseController<PondController>
    {
        private readonly IPondService _pondService;

        public PondController(ILogger<PondController> logger, IPondService pondService) : base(logger)
        {
            _pondService = pondService;
        }

        [HttpPost(ApiEndPointConstant.Pond.PondsEndpoint)]
        [ProducesResponseType(typeof(PondResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> CreatePond([FromForm] CreatePondRequest createPondRequest)
        {
            var response = await _pondService.CreatePond(createPondRequest);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.Pond.PondEndpoint)]
        [ProducesResponseType(typeof(PondResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> GetPondById([FromRoute] Guid id)
        {
            var response = await _pondService.GetPondById(id);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.Pond.PondsEndpoint)]
        [ProducesResponseType(typeof(IPaginate<PondResponse>), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> GetPonds([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _pondService.GetPonds(page, size);
            return Ok(response);
        }
        [HttpDelete(ApiEndPointConstant.Pond.PondDeleteEndpoint)]
        [ProducesResponseType(typeof(PondResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> DeletePond([FromRoute] Guid id)
        {
            var response = await _pondService.DeletePondById(id);
            return Ok(response);
        }

        [HttpPut(ApiEndPointConstant.Pond.UpdateInfoEndpoint)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> UpdatePondInfo([FromRoute] Guid id, [FromBody] UpdatePondRequest updatePondRequest)
        {
            var response = await _pondService.UpdatePondInfo(id, updatePondRequest);
            return Ok(response);
        }

        [HttpPut(ApiEndPointConstant.Pond.UpdateImgEndPoint)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> UpdatePondImage([FromRoute] Guid id, IFormFile imgFile)
        {
            var response = await _pondService.UpdatePondImage(id, imgFile);
            return Ok(response);
        }

    }
}
