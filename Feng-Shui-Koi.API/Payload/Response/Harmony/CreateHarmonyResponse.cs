namespace Feng_Shui_Koi.API.Payload.Response.Harmony
{
    public class CreateHarmonyResponse
    {
        public Guid Id { get; set; }
        public Guid FishId { get; set; }
        public Guid PondId { get; set; }
        public int Point { get; set; }
        public string Description { get; set; }
        public string FishName { get; set; }
        public string PondMaterial { get; set; }
    }
}
