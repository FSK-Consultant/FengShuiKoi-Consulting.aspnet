using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Blog;
using Feng_Shui_Koi.API.Payload.Response.Blog;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Validators;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Controllers
{
    [ApiController]
    public class BlogController : BaseController<BlogController>
    {
        private readonly IBlogService _blogService;
        public BlogController(ILogger<BlogController> logger, IBlogService blogService) : base(logger)
        {
            _blogService = blogService;
        }

        [HttpPost(ApiEndPointConstant.Blog.BlogsEndpoint)]
        [ProducesResponseType(typeof(CreateBlogResponse), StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin, RoleEnum.User)]
        public async Task<IActionResult> CreateBlog([FromForm] CreateBlogRequest createBlogRequest)
        {
            var response = await _blogService.CreateBlog(createBlogRequest);
            if (response == null)
            {
                _logger.LogError($"Create new blog failed with userId:  {createBlogRequest.UserId}");
                return Problem($"{MessageConstant.BlogMessage.CreateBlogFailed}");
            }
            return CreatedAtAction(nameof(CreateBlog), response);
        }

        [HttpGet(ApiEndPointConstant.Blog.BlogEndpoint)]
        [ProducesResponseType(typeof(GetBlogResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBlogById([FromRoute] Guid id)
        {
            var response = await _blogService.GetBlogById(id);
            return Ok(response);
        }

        [HttpGet(ApiEndPointConstant.Blog.BlogsEndpoint)]
        [ProducesResponseType(typeof(IPaginate<GetBlogResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBlogs([FromQuery]string? status, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var response = await _blogService.GetBlogs(status, page, size);
            return Ok(response);
        }

        [HttpPut(ApiEndPointConstant.Blog.ReviewBlogEndpoint)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> ReviewBlog([FromRoute] Guid id, [FromBody] UpdateBlogRequest updateBlogRequest)
        {
            bool isSuccessful = await _blogService.ReviewBlog(id, updateBlogRequest.Status);
            if (!isSuccessful)
            {
                _logger.LogError($"Review blog failed with blogId: {id}");
                return Problem($"{MessageConstant.BlogMessage.UpdateStatusFailed}");
            }
            return Ok(isSuccessful);
        }

        [HttpGet(ApiEndPointConstant.Blog.BlogDailyReport)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<BlogDailyReport> GetBlogDailyReport([FromQuery] DateOnly date)
        {
            var response = await _blogService.GetBlogDailyReport(date);
            return response;
        }

        [HttpGet(ApiEndPointConstant.Blog.BlogRangeReport)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [CustomAuthorize(RoleEnum.Admin)]
        public async Task<BlogRangeReport> GetBlogRangeReport([FromQuery] DateOnly startDate, [FromQuery] DateOnly endDate)
        {
            var response = await _blogService.GetBlogRangeReport(startDate, endDate);
            return response;
        }
    }
}
