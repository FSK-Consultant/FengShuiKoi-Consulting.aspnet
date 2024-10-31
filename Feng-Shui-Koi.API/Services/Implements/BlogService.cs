using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Blog;
using Feng_Shui_Koi.API.Payload.Response.Blog;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Xml.Schema;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class BlogService : BaseService<BlogService>, IBlogService
    {
        private readonly IFirebaseService _firebaseService;
        public BlogService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<BlogService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, IFirebaseService firebaseService) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _firebaseService = firebaseService;
        }

        public async Task<CreateBlogResponse> CreateBlog(CreateBlogRequest request)
        {
            var user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: p => p.Id.Equals(request.UserId));
            if (user == null) throw new BadHttpRequestException(MessageConstant.UserMessage.UserNotFound);
            string urlImg = null;
            urlImg = await _firebaseService.UploadImage(request.Image);
            Blog blog = _mapper.Map<Blog>(request);
            blog.Id = Guid.NewGuid();
            blog.CreateAt = DateTime.UtcNow.AddHours(7);
            blog.UpdateAt = DateTime.UtcNow.AddHours(7);
            blog.Status = BlogStatus.Pending.GetDescriptionFromEnum();
            blog.UrlImg = urlImg;
            blog.UserId = user.Id;
            await _unitOfWork.GetRepository<Blog>().InsertAsync(blog);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            CreateBlogResponse blogResponse = null;
            if (isSuccessful)
            {
                blogResponse = _mapper.Map<CreateBlogResponse>(blog);
            }
            return blogResponse;
        }

        public async Task<GetBlogResponse> GetBlogById(Guid id)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.BlogMessage.EmptyBlogId);
            var blog = await _unitOfWork.GetRepository<Blog>().SingleOrDefaultAsync(
                predicate: p => p.Id.Equals(id),
                include: x => x.Include(x => x.User));
            if (blog == null) throw new KeyNotFoundException(MessageConstant.BlogMessage.BlogNotFound);
            var blogResponse = _mapper.Map<GetBlogResponse>(blog);
            blogResponse.UserInfo = new UserInfo
            {
                Id = blog.User.Id,
                FullName = blog.User.FullName,
                ProfileImageUrl = blog.User.UrlImg
            };
            return blogResponse;
        }

        public async Task<IPaginate<GetBlogResponse>> GetBlogs(string? status, int page, int size)
        {
            IPaginate<GetBlogResponse> blogs = await _unitOfWork.GetRepository<Blog>().GetPagingListAsync(
                selector: x => new GetBlogResponse
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    CreateAt = x.CreateAt,
                    UrlImg = x.UrlImg,
                    Status = x.Status,
                    UserInfo = new UserInfo
                    {
                        Id = x.User.Id,
                        FullName = x.User.FullName,
                        ProfileImageUrl = x.User.UrlImg
                    }
                },
                predicate: x => string.IsNullOrEmpty(status) || x.Status.Equals(status),
                include: x => x.Include(x => x.User),
                orderBy: x => x.OrderByDescending(x => x.CreateAt),
                page: page,
                size: size);
            return blogs;
        }

        public async Task<IPaginate<GetBlogResponse>> GetBlogsByUserId(string? status, Guid userId, int page, int size)
        {
            if (userId == Guid.Empty)
                throw new BadHttpRequestException(MessageConstant.UserMessage.EmptyUserId);

            IPaginate<GetBlogResponse> blogs = await _unitOfWork.GetRepository<Blog>().GetPagingListAsync(
                selector: x => new GetBlogResponse
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    CreateAt = x.CreateAt,
                    UrlImg = x.UrlImg
                },
                predicate: x => x.UserId.Equals(userId) &&
                                (string.IsNullOrEmpty(status) || x.Status.Equals(status)),
                orderBy: x => x.OrderByDescending(x => x.CreateAt),
                page: page,
                size: size
            );

            return blogs;
        }

        public async Task<bool> ReviewBlog(Guid Id, string status)
        {
            if (Id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.BlogMessage.EmptyBlogId);
            var blog = await _unitOfWork.GetRepository<Blog>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(Id));
            if (blog == null) throw new KeyNotFoundException(MessageConstant.BlogMessage.BlogNotFound);
            if (!status.Equals(BlogStatus.Approved.GetDescriptionFromEnum())
                && !status.Equals(BlogStatus.Rejected.GetDescriptionFromEnum()))
                throw new BadHttpRequestException(MessageConstant.BlogMessage.InvalidBlogStatus);
            blog.Status = status;
            blog.UpdateAt = DateTime.UtcNow.AddHours(7);
            _unitOfWork.GetRepository<Blog>().UpdateAsync(blog);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            return isSuccessful;
        }

        public async Task<BlogDailyReport> GetBlogDailyReport(DateOnly date)
        {
            if (date > DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7))) throw new BadHttpRequestException(MessageConstant.BlogMessage.ReportDateIsInFuture);

            var allPosts = await _unitOfWork.GetRepository<Blog>()
                .CountAsync(predicate: x => DateOnly.FromDateTime(x.CreateAt.Value) == date);

            var approvedPosts = await _unitOfWork.GetRepository<Blog>()
                .CountAsync(predicate: x => DateOnly.FromDateTime(x.CreateAt.Value) == date && x.Status == BlogStatus.Approved.GetDescriptionFromEnum());

            var rejectedPosts = await _unitOfWork.GetRepository<Blog>()
                .CountAsync(predicate: x => DateOnly.FromDateTime(x.CreateAt.Value) == date && x.Status == BlogStatus.Rejected.GetDescriptionFromEnum());

            var pendingPosts = await _unitOfWork.GetRepository<Blog>()
                .CountAsync(predicate: x => DateOnly.FromDateTime(x.CreateAt.Value) == date && x.Status == BlogStatus.Pending.GetDescriptionFromEnum());

            return new BlogDailyReport
            {
                Date = date,
                AllPost = allPosts,
                ApprovedPosts = approvedPosts,
                RejectedPosts = rejectedPosts,
                PendingPosts = pendingPosts
            };
        }

        public async Task<BlogRangeReport> GetBlogRangeReport(DateOnly startDate, DateOnly endDate)
        {
            DateOnly currentDate = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
            if (startDate > endDate)
                throw new BadHttpRequestException(MessageConstant.BlogMessage.StartDateIsGreaterThanEndDate);
            if (startDate > currentDate || endDate > currentDate)
                throw new BadHttpRequestException(MessageConstant.BlogMessage.ReportDateIsInFuture);

            int totalAllPosts = 0;
            int totalPendingPosts = 0;
            int totalApprovedPosts = 0;
            int totalRejectedPosts = 0;

            for (DateOnly date = startDate; date <= endDate; date = date.AddDays(1))
            {
                totalAllPosts += await _unitOfWork.GetRepository<Blog>()
                    .CountAsync(predicate: x => DateOnly.FromDateTime(x.CreateAt.Value) == date);

                totalPendingPosts += await _unitOfWork.GetRepository<Blog>()
                    .CountAsync(predicate: x => DateOnly.FromDateTime(x.CreateAt.Value) == date &&
                                                x.Status == BlogStatus.Pending.GetDescriptionFromEnum());

                totalApprovedPosts += await _unitOfWork.GetRepository<Blog>()
                    .CountAsync(predicate: x => DateOnly.FromDateTime(x.CreateAt.Value) == date &&
                                                x.Status == BlogStatus.Approved.GetDescriptionFromEnum());

                totalRejectedPosts += await _unitOfWork.GetRepository<Blog>()
                    .CountAsync(predicate: x => DateOnly.FromDateTime(x.CreateAt.Value) == date &&
                                                x.Status == BlogStatus.Rejected.GetDescriptionFromEnum());
            }
            return new BlogRangeReport
            {
                startDate = startDate,
                endDate = endDate,
                AllPosts = totalAllPosts,
                PendingPosts = totalPendingPosts,
                ApprovedPosts = totalApprovedPosts,
                RejectedPosts = totalRejectedPosts
            };
        }
    }
}
