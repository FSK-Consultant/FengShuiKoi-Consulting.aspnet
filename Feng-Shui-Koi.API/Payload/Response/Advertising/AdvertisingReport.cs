namespace Feng_Shui_Koi.API.Payload.Response.Advertising
{
    public class AdvertisingReport
    {
        public DateTime Date { get; set; }
        public int AllPosts { get; set; }
        public int ApprovedPosts { get; set; }
        public int DeclinedPosts { get; set; }
        public int PendingPosts { get; set; }
    }
}
