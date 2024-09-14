using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Username is required")]
        public string LoginKey { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [MaxLength(64, ErrorMessage = "Password's max length is 64 characters")]
        public string Password { get; set; }
    }
}
