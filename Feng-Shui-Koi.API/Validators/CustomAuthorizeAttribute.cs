using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Utils;
using Microsoft.AspNetCore.Authorization;

namespace Feng_Shui_Koi.API.Validators
{
    public class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        public CustomAuthorizeAttribute(params RoleEnum[] roleEnums)
        {
            var allowedRolesAsString = roleEnums.Select(x => x.GetDescriptionFromEnum());
            Roles = string.Join(",", allowedRolesAsString);
        }
    }
}
