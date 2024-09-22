using AutoMapper;
using Feng_Shui_Koi.API.Payload.Request.Fish;
using Feng_Shui_Koi.API.Payload.Response.Fish;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class FishService : BaseService<Fish>, IFishService
    {
        private readonly IFirebaseService _firebaseService;
        public FishService(IUnitOfWork<FengShuiKoiContext> unitOfWork, ILogger<Fish> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, IFirebaseService firebaseService) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _firebaseService = firebaseService;
        }

        public Task<CreateFishResponse> CreateFish(CreateFishRequest createFishRequest)
        {
            throw new NotImplementedException();
        }

        public Task<GetFishResponse> GetFishById(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<IPaginate<GetFishResponse>> GetFishes(int page, int size)
        {
            throw new NotImplementedException();
        }

        public Task<string> UpdateFishImage(Guid id, IFormFile imageFile)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateFishInfo(Guid id, UpdateFishRequest updateFishRequest)
        {
            throw new NotImplementedException();
        }

    }
}