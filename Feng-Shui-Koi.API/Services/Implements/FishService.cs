using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Fish;
using Feng_Shui_Koi.API.Payload.Response.Fish;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class FishService : BaseService<Fish>, IFishService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IAuthService _authservice;
        public FishService(IUnitOfWork<FengShuiKoiContext> unitOfWork, ILogger<Fish> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, IFirebaseService firebaseService, IAuthService authService) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _firebaseService = firebaseService;
            _authservice = authService;
        }

        // CREATE FISH
        public async Task<FishResponse> CreateFish(FishRequest createFishRequest)
        {
            // Check if a fish with the same name already exists in the repository
            var existFish = await _unitOfWork.GetRepository<Fish>().SingleOrDefaultAsync(predicate: p => p.Name.Equals(createFishRequest.Name));

            // Existfish khác null ==> có fish trùng tên: Báo lỗi "Tên cá đã tồn tại"
            if (existFish != null) throw new BadHttpRequestException(MessageConstant.FishMessage.FishNameAlreadyExist);

            // Khởi tạo instance _logger, dùng LoginInformation để log thông tin tạo mới cá
            _logger.LogInformation($"Create new fish with name {createFishRequest.Name}");

            // Dùng các thuộc tính của object createFishRequest để tạo 1 instance mới cho class fish
            Fish newFish = _mapper.Map<Fish>(createFishRequest);

            //Khai báo theo DB
            newFish.Id = Guid.NewGuid();
            newFish.Name = String.IsNullOrEmpty(createFishRequest.Name) ? "Fish" : createFishRequest.Name;
            newFish.Color = String.IsNullOrEmpty(createFishRequest.Color) ? "Color" : createFishRequest.Color;
            newFish.Size = String.IsNullOrEmpty(createFishRequest.Size) ? "Size" : createFishRequest.Size;
            newFish.Description = createFishRequest.Description;
            newFish.UrlImg = FirebaseConstant.UrlDefaultImg;

            // Insert the new fish into the repository asynchronously
            await _unitOfWork.GetRepository<Fish>().InsertAsync(newFish);

            // kiểm tra bước xác nhận lưu tiến trình database
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;

            // Khởi tạo object để trả về thông tin
            FishResponse fishResponse = null;

            // Check xem đã lưu đc vào DB chưa ?
            if (isSuccessful)
            {
                // Ghi object newFish có các thuộc tình được khao báo phía trên vào Object trả về
                fishResponse = _mapper.Map<FishResponse>(newFish);
            }
            // trả về object
            return fishResponse;
        }

        public Task<FishResponse> GetFishById(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<IPaginate<FishResponse>> GetFishes(int page, int size)
        {
            throw new NotImplementedException();
        }

        public Task<string> UpdateFishImage(Guid id, IFormFile imageFile)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateFishInfo(Guid id, FishRequest updateFishRequest)
        {
            throw new NotImplementedException();
        }

    }
}