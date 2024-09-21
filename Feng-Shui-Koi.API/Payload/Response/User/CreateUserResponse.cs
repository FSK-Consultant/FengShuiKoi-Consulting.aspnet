namespace Feng_Shui_Koi.API.Payload.Response.User
{
    public class CreateUserResponse
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? UrlImg { get; set; }
        public string Status { get; set; }
        public string? Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; }
    }
}
