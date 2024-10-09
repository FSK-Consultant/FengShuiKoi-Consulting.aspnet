using Feng_Shui_Koi.API.Payload.Request.Element;
using Feng_Shui_Koi.API.Payload.Response.Element;
namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IElementService
    {
        Task<ElementRespond> GetElementByBirthDate(DateOnly birthDate);
        
    }
}
