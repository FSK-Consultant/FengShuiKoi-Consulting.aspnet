using Feng_Shui_Koi.API.Payload.Request.Advertising;
using Feng_Shui_Koi.API.Payload.Response.Advertising;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IAdvertisingService
    {
        Task<CreateAdvertisingResponse> CreateAdvertising(CreateAdvertisingRequest createAdvertisingRequest);
        Task<GetAdvertisingResponse> GetAdvertisingById(Guid id);
        Task<IPaginate<GetAdvertisingResponse>> GetAdvertisings(string? orderBy, string? itemType, string? status, int page, int size);
        Task<bool> UpdateAdvertising(Guid id, UpdateAdvertisingRequest updateAdvertisingRequest);
        Task<AdvertisingDailyReport> GetDailyReport(DateOnly date);
        Task<AdvertisingReport> CombinedRangeReport(DateOnly startDate, DateOnly endDate);
        Task<IPaginate<GetAdvertisingResponse>> GetAdvertisingByUserId(string? status, Guid userId, int page, int size);
    }
}
