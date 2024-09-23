using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Services.Interfaces;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Cloud.Storage.V1;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class FirebaseService : IFirebaseService
    {
        private IConfiguration _config;
        private FirebaseApp _firebaseApp;
        private StorageClient _storageClient;

        public FirebaseService(IConfiguration config, StorageClient storageClient, FirebaseApp firebaseApp)
        {
            _config = config;
            _firebaseApp = firebaseApp;
            _storageClient = storageClient;
        }
        public async Task<string> UploadImage(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new BadHttpRequestException(MessageConstant.ImageMessage.InvalidImgFile);
            string fileName;
            try
            {

                fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                using (var stream = file.OpenReadStream())
                {
                    var contentType = file.ContentType;
                    await _storageClient.UploadObjectAsync(FirebaseConstant.BucketName, fileName, contentType, stream);
                }
            }catch(Exception e)
            {
                throw new Exception(MessageConstant.ImageMessage.UploadImgFailed);
            }
            return $"{FirebaseConstant.FireBaseStorageUrl}/{FirebaseConstant.BucketName}/o/{Uri.EscapeDataString(fileName)}?alt=media";
        }
    }
}
