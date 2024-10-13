using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.User
{
    public class ChangePasswordRequest 
    {
        [Required(ErrorMessage = "OldPassword is required")]
        [DefaultValue("")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "NewPassword is required")]
        [DefaultValue("")]
        public string NewPassword { get; set; }
        
        [Required(ErrorMessage = "ConfirmPassword is required")]
        [DefaultValue("")]
        public string ConfirmPassword { get; set; }
    }
}
