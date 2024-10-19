using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Harmony
{
    public class UpdateHarmonyRequest
    {
        [Required(ErrorMessage = "Point is required")]
        public int point { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string description { get; set; }
    }
}
