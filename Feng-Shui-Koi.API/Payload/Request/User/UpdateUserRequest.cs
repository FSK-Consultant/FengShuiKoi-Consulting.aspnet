using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.User
{
    public class UpdateUserRequest
    {
        [MaxLength(20, ErrorMessage = "FullName's max length is 20 characters")]
        public string? FullName { get; set; }

        [MaxLength(50, ErrorMessage = "Email's max length is 50 characters")]
        public string? Email { get; set; }

        [MaxLength(10, ErrorMessage = "Gender's max length is 10 characters")]
        public string? Gender { get; set; }

        public DateOnly? BirthDate { get; set; }

    }
}
