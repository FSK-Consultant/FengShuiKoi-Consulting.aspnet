using Feng_Shui_Koi.API.Payload.Request.FengShui;
using Feng_Shui_Koi.API.Payload.Response.Element;
using Feng_Shui_Koi.API.Payload.Response.FengShui;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IFengShuiService
    {
        //Task<GetFengShuiResponse> GetFengShuiByElement(GetFengShuiRequest getFengShuiRequest);
        //Task<GetFengShuiResponse> GetFengShuiByElement(String Element);
        Task<GetFengShuiResponse> GetFengShuiById(Guid Id);
        Task<IPaginate<GetFengShuiResponse>> GetAllFengShui(int page, int size);
        Task<ElementRespond> GetElementByBirthDate(DateOnly birthDate);
    }
}
