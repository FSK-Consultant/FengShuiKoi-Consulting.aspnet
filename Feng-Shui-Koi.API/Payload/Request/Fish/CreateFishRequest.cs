using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Fish
{
    public class CreateFishRequest
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(50, ErrorMessage = "Fish Name max length is 50 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Color is required")]
        [MaxLength(20, ErrorMessage = "Color max length is 20 characters")]
        public string Color { get; set; }

        [Required(ErrorMessage = "Size is required")]
        [MaxLength(20, ErrorMessage = "Size max length is 20 characters")]
        public string Size { get; set; }

        [MaxLength(255, ErrorMessage = "Description max length is 255 characters")]
        public string? Description { get; set; }

        public IFormFile? Image { get; set; }

        [Required(ErrorMessage = "ItemTypeName is required")]
        public string ItemTypeName { get; set; }
    }
}
