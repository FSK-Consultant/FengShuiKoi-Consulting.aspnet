using Feng_Shui_Koi.API.Payload.Request.Harmony;
using Feng_Shui_Koi.API.Payload.Response.Harmony;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IHarmonyService
    {
        Task<CreateHarmonyResponse> CreateHarmony(CreateHarmonyRequest createHarmonyRequest);
        Task<IPaginate<GetHarmonyResponse>> GetHarmonies(Guid fishId, Guid pondId, int page, int size);
        //Task<GetHarmonyResponse> GetHarmony(Guid fishId, Guid pondId);
        Task<bool> DeleteHarmonyById(Guid fishId, Guid pondId);
    }
}
