namespace Feng_Shui_Koi.API.Payload.Response.Advertising
{
    public class GetAdvertisingResponse
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }

        public string? Description { get; set; }
        public decimal? Price { get; set; }

        public DateTime? CreateAt { get; set; }

        public DateTime? UpdateAt { get; set; }

        public string UrlImg { get; set; }

        public DateTime ExpiredAt { get; set; }

        public string Status { get; set; }

        public string ItemTypeName { get; set; }

        public Guid UserId { get; set; }
        public string UserName { get; set; }

        public string PaymentPlanName { get; set; }
    }
}
