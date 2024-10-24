namespace Feng_Shui_Koi.API.Payload.Response.Blog
{
    public class BlogRangeReport
    {
        public DateOnly startDate { get; set; }
        public DateOnly endDate { get; set; }
        public int AllPosts { get; set; }
        public int PendingPosts { get; set; }
        public int ApprovedPosts { get; set; }
        public int RejectedPosts { get; set; }
    }
}
