using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.User
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Username is required")]
        public string LoginKey { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}
