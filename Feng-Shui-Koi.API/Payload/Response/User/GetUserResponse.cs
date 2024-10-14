namespace Feng_Shui_Koi.API.Payload.Response.User
{
    public class GetUserResponse
    {
        public Guid Id { get; set; }

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public DateTime? CreateAt { get; set; }

        public DateTime? UpdateAt { get; set; }

        public string? UrlImg { get; set; }

        public string Status { get; set; }

        public string? Gender { get; set; }

        public string PhoneNumber { get; set; }

        public DateOnly Birthdate { get; set; }

        public Guid FengShuiId { get; set; }
        public string FengShuiName { get; set; }
        public string Role { get; set; }
    }
}
