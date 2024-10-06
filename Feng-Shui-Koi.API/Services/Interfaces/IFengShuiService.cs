using Feng_Shui_Koi.API.Payload.Request.FengShui;
using Feng_Shui_Koi.API.Payload.Response.FengShui;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IFengShuiService
    {
        //Task<GetFengShuiResponse> GetFengShuiByElement(GetFengShuiRequest getFengShuiRequest);
        Task<GetFengShuiResponse> GetFengShuiByElement(String Element);
    }
}
