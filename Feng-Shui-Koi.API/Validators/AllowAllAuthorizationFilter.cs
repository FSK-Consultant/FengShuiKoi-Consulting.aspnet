using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace Feng_Shui_Koi.API.Validators
{
    public class AllowAllAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            return true;
        }
    }
}
