namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface IFirebaseService
    {
        Task<string> UploadImage(IFormFile file);

    }
}
