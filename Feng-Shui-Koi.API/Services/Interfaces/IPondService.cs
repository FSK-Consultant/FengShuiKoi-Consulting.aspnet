using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Request.Pond;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.Pond;
using Feng_Shui_Koi.Domain.Paginate;
namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IPondService
    {
        Task<PondResponse> CreatePond(CreatePondRequest createPondRequest);
        Task<PondResponse> GetPondById(Guid id);
        Task<IPaginate<PondResponse>> GetPonds(int page, int size);
        Task<bool> UpdatePondInfo(Guid id, UpdatePondRequest updatePondRequest);
        Task<string> UpdatePondImage(Guid id, IFormFile imageFile);
    }
}
