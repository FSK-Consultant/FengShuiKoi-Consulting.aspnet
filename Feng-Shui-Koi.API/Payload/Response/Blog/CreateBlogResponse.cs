namespace Feng_Shui_Koi.API.Payload.Response.Blog
{
    public class CreateBlogResponse
    {
        public Guid Id { get; set; }

        public string Title { get; set; }

        public DateTime? CreateAt { get; set; }

        public string Status { get; set; }

        public string? UrlImg { get; set; }

    }
}
