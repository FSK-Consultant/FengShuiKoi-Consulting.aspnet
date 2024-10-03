using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Blog
{
    public class UpdateBlogRequest
    {
        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }
    }
}
