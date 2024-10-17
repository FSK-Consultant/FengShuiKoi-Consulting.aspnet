using Feng_Shui_Koi.API.Payload.Request.Harmony;
using Feng_Shui_Koi.API.Payload.Response.Harmony;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IHarmonyService
    {
        Task<CreateHarmonyResponse> CreateHarmony(CreateHarmonyRequest createHarmonyRequest);
        Task<IPaginate<GetHarmonyResponse>> GetHarmonies(int page, int size);
        Task<GetHarmonyResponse> GetHarmonyById(Guid FishId, Guid PondId);
        Task<bool> DeleteHarmonyById(Guid fishId, Guid pondId);
    }
}
