namespace Feng_Shui_Koi.API.Payload.Request.Harmony
{
    public class CreateHarmonyRequest
    {
        public Guid FishId { get; set; }
        public Guid PondId { get; set; }
        public int Point { get; set; }
        public string Description { get; set; }
    }
}
