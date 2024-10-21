using Feng_Shui_Koi.API.Payload.Request.Fish;
using Feng_Shui_Koi.API.Payload.Response.Fish;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.AspNetCore.Mvc;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IFishService
    {
        Task<FishResponse> CreateFish(CreateFishRequest createFishRequest);
        Task<FishResponse> GetFishById(Guid id);
        Task<IPaginate<FishResponse>> GetFishes(int page, int size);
        Task<bool> UpdateFishInfo(Guid id, UpdateFishRequest updateFishRequest);
        Task<string> UpdateFishImage(Guid id, IFormFile imageFile);
        Task<bool> DeleteFishById([FromRoute] Guid id);
    }
}
