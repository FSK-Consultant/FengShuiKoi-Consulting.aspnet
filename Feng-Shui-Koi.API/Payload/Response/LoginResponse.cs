using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Entites;

namespace Feng_Shui_Koi.API.Payload.Response
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public String Status { get; set; }
        public string? UrlImg { get; set; }
        public string Role { get; set; }

        public LoginResponse(Guid id, string? fullname, string status, string? urlImg, string role)
        {
            Id = id;
            FullName = fullname;
            Status = status;
            UrlImg = urlImg;
            Role = role;
        }
    }
}
