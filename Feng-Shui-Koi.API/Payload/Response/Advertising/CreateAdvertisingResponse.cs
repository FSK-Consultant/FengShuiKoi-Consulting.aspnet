namespace Feng_Shui_Koi.API.Payload.Response.Advertising
{
    public class CreateAdvertisingResponse
    {
        public Guid Id { get; set; }

        public string? Description { get; set; }

        public DateTime? CreateAt { get; set; }

        public string UrlImg { get; set; }

        public string Status { get; set; }

        public string ItemTypeName { get; set; }

        public string? Title { get; set; }

        public decimal? Price { get; set; }
    }
}
