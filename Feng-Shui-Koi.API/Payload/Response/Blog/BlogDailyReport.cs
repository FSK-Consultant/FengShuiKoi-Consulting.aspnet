namespace Feng_Shui_Koi.API.Payload.Response.Blog
{
    public class BlogDailyReport
    {
        public DateOnly Date { get; set; }
        public int AllPost { get; set; }
        public int PendingPosts { get; set; }
        public int ApprovedPosts { get; set; }
        public int RejectedPosts { get; set; }
    }
}
