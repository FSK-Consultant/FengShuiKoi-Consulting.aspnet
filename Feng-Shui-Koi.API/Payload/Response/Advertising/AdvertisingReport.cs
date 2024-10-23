namespace Feng_Shui_Koi.API.Payload.Response.Advertising
{
    public class AdvertisingReport
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int AllPosts { get; set; }
        public int DraftPosts { get; set; }
        public int PendingPosts { get; set; }
        public int ApprovedPosts { get; set; }
        public int RejectedPosts { get; set; }
        public int ExpiredPosts { get; set; }
    }
}
