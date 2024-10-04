using Feng_Shui_Koi.API.Payload.Request.Verification;
using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.User
{
    public class CreateUserRequest
    {

        [MaxLength(20, ErrorMessage = "FullName's max length is 20 characters")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "PhoneNumber is required")]
        [MaxLength(20, ErrorMessage = "PhoneNumber's max length is 20 characters")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        [MaxLength(10, ErrorMessage = "Gender's max length is 10 characters")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "BirthDate is required")]
        public DateOnly BirthDate { get; set; }

        //[Required(ErrorMessage = "checkOtpRequest is required")]
        //public CheckOtpRequest checkOtpRequest { get; set; }
    }
}
