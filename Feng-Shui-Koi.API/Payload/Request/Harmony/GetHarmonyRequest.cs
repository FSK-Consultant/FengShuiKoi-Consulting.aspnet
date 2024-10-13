using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Harmony
{
    public class GetHarmonyRequest
    {
        [Required(ErrorMessage = "FishId is required")]
        public Guid FishId { get; set; }

        [Required(ErrorMessage = "PondId is required")]
        public Guid PondId { get; set; }
    }
}
