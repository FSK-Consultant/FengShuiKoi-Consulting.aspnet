namespace Feng_Shui_Koi.API.Payload.Response.Blog
{
    public class BlogRangeReport
    {
        public DateOnly startDate { get; set; }
        public DateOnly endDate { get; set; }
        public int Pending { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
    }
}
