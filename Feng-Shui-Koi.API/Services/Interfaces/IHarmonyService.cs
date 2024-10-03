using Feng_Shui_Koi.API.Payload.Request.Harmony;
using Feng_Shui_Koi.API.Payload.Response.Harmony;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IHarmonyService
    {
        Task<CreateHarmonyResponse> CreateHarmony(CreateHarmonyRequest createHarmonyRequest);
        Task<GetHarmonyResponse> GetHarmony(GetHarmonyRequest getHarmonyRequest);
    }
}
