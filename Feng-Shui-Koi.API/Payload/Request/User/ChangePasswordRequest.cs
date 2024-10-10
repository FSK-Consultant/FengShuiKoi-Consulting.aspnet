using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.User
{
    public class ChangePasswordRequest 
    {
        [Required(ErrorMessage = "OldPassword is required")]
        public string OldPassword { get; set; }
        [Required(ErrorMessage = "NewPassword is required")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "ConfirmPassword is required")]
        public string ConfirmPassword { get; set; }
    }
}
