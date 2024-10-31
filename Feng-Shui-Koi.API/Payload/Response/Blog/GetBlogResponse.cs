using FirebaseAdmin.Auth;

namespace Feng_Shui_Koi.API.Payload.Response.Blog
{
    public class GetBlogResponse
    {
        public Guid Id { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public DateTime? CreateAt { get; set; }

        public string? UrlImg { get; set; }

        public string? Status { get; set; }

        public UserInfo UserInfo { get; set; }
    }

    public class UserInfo
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
}
