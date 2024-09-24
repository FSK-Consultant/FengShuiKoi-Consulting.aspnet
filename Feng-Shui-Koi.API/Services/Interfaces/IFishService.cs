using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Request.Fish;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.Fish;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IFishService
    {
        Task<CreateFishResponse> CreateFish(CreateFishRequest createFishRequest);
        Task<GetFishResponse> GetFishById(Guid id);
        Task<IPaginate<GetFishResponse>> GetFishes(int page, int size);
        Task<bool> UpdateFishInfo(Guid id, UpdateFishRequest updateFishRequest);
        Task<string> UpdateFishImage(Guid id, IFormFile imageFile);
    }
}
