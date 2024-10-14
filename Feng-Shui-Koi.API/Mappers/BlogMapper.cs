using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.Blog;
using Feng_Shui_Koi.API.Payload.Response.Blog;
using Feng_Shui_Koi.Domain.Entites;

namespace Feng_Shui_Koi.API.Mappers
{
    public class BlogMapper : Profile
    {
        public BlogMapper()
        {
            CreateMap<CreateBlogRequest, Blog>();
            CreateMap<Blog, CreateBlogResponse>();
            CreateMap<Blog, GetBlogResponse>();
        }

    }
}
