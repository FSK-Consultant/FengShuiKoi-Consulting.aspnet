namespace Feng_Shui_Koi.API.Payload.Response.Advertising
{
    public class AdvertisingDailyReport
    {
        public DateOnly Date { get; set; }
        public int AllPosts { get; set; }
        public int DraftPosts { get; set; }
        public int PendingPosts { get; set; }
        public int ApprovedPosts { get; set; }
        public int RejectedPosts { get; set; }
        public int ExpiredPosts { get; set; }
    }
}
