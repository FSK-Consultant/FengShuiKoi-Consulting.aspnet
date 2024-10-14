using Feng_Shui_Koi.Domain.Entites;

namespace Feng_Shui_Koi.API.Payload.Response.Pond
{
    public class PondResponse
    {
        public Guid Id { get; set; }

        public string? Material { get; set; }

        public string? Shape { get; set; }

        public string? WaterLevel { get; set; }

        public string? Description { get; set; }

        public string? UrlImg { get; set; }

    }
}
