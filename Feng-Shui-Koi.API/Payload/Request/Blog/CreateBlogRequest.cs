using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Blog
{
    public class CreateBlogRequest
    {
        [Required(ErrorMessage = "UserId is required")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [MaxLength(255, ErrorMessage = "Title's max length is 255 characters")]
        public string Title { get; set; }


        [Required(ErrorMessage = "Description is required")]
        public string? Description { get; set; }
        public IFormFile? Image { get; set; }
    }
}
