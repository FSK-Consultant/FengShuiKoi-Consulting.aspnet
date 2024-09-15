namespace Feng_Shui_Koi.API.Payload.Response.User
{
    public class UserResponse
    {
        public Guid Id { get; set; }

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public DateTime? CreateAt { get; set; }

        public DateTime? UpdateAt { get; set; }

        public string? UrlImg { get; set; }

        public string Status { get; set; } = null!;

        public string? Gender { get; set; }

        public string PhoneNumber { get; set; } = null!;
    }
}
