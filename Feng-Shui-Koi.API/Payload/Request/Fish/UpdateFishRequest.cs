using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Fish
{
    public class UpdateFishRequest
    {
        [MaxLength(50, ErrorMessage = "Name's max length is 50 characters")]
        public string Name { get; set; }

        [MaxLength(20, ErrorMessage = "Color's max length is 20 characters")]
        public string Color { get; set; }
        
        [MaxLength(20, ErrorMessage = "Size's max length is 20 characters")]
        public string Size { get; set; }

        [MaxLength(255, ErrorMessage = "Description's max length is 255 characters")]
        public string? Description { get; set; }

        // VARCHAR(MAX)
        public string? UrlImg { get; set; }
    }
}
