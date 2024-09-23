using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Verification
{
    public class CheckOtpRequest
    {
        [Required(ErrorMessage = "RequestId is required")]
        public string RequestId { get; set; }
        [Required(ErrorMessage = "Otp is required")]
        public string Otp { get; set; }
    }
}
