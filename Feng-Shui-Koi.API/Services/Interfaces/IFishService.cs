using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Request.Fish;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.Fish;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IFishService
    {
        Task<FishResponse> CreateFish(FishRequest createFishRequest);
        Task<FishResponse> GetFishById(Guid id);
        Task<IPaginate<FishResponse>> GetFishes(int page, int size);
        Task<bool> UpdateFishInfo(Guid id, FishRequest updateFishRequest);
        Task<string> UpdateFishImage(Guid id, IFormFile imageFile);
    }
}
