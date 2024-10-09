namespace Feng_Shui_Koi.API.Payload.Response.FengShui
{
    public class GetFengShuiResponse
    {
        public Guid Id { get; set; }
        public string Element { get; set; }
        public string Direction { get; set; }
        public string Color { get; set; }
        public string LuckyNumber { get; set; }
        public string Description { get; set; }
    }
}
