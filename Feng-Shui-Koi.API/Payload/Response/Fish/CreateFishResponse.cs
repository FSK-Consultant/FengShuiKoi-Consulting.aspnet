namespace Feng_Shui_Koi.API.Payload.Response.Fish
{
    public class CreateFishResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public string? Description { get; set; }
        public string? UrlImg { get; set; }
    }
}
