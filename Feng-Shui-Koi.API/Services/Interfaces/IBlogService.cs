using Feng_Shui_Koi.API.Payload.Request.Blog;
using Feng_Shui_Koi.API.Payload.Response.Blog;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IBlogService
    {
        Task<CreateBlogResponse> CreateBlog(CreateBlogRequest request);
        Task<GetBlogResponse> GetBlogById(Guid id);
        Task<IPaginate<GetBlogResponse>> GetBlogsByUserId(string? status, Guid userId, int page, int size);
        Task<IPaginate<GetBlogResponse>> GetBlogs(string? status, int page, int size);
        Task<bool> ReviewBlog(Guid Id, string status);
        Task<BlogDailyReport> GetBlogDailyReport([FromQuery] DateOnly date);
        Task<BlogRangeReport> GetBlogRangeReport(DateOnly startDate, DateOnly endDate);
    }
}
