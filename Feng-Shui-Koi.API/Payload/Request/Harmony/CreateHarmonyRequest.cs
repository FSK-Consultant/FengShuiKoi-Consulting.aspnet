using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Harmony
{
    public class CreateHarmonyRequest
    {
        [Required(ErrorMessage = "FishId is required")]
        public Guid FishId { get; set; }

        [Required(ErrorMessage = "PondId is required")]
        public Guid PondId { get; set; }
        
        [Required(ErrorMessage = "Point is required")]
        public int Point { get; set; }
        
        public string Description { get; set; }
    }
}
