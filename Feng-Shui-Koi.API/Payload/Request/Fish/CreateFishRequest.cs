using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Fish
{
    public class CreateFishRequest
    {
        [MaxLength(50, ErrorMessage = "Fish Name max length is 50 characters")]
        public string Name { get; set; }

        [MaxLength(20, ErrorMessage = "Color max length is 20 characters")]
        public string Color { get; set; }

        [MaxLength(20, ErrorMessage = "Size max length is 20 characters")]
        public string Size { get; set; }

        [MaxLength(255, ErrorMessage = "Description max length is 255 characters")]
        public string? Description { get; set; }

        //VARCHAR(MAX)
        public string? UrlImg { get; set; }

    }
}
