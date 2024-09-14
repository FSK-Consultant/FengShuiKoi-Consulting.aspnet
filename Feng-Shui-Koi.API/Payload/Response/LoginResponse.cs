using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Models;

namespace Feng_Shui_Koi.API.Payload.Response
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public AccountStatus Status { get; set; }

        public string? UrlImg { get; set; }

        public LoginResponse(Guid id, string? fullname, string status, string? urlImg)
        {
            Id = id;
            FullName = fullname;
            Status = EnumUtil.ParseEnum<AccountStatus>(status);
            UrlImg = urlImg;
        }
    }
}
