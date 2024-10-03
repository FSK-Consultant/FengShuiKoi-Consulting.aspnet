using AutoMapper;
using Feng_Shui_Koi.API.Constants;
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
        public FishService(IUnitOfWork<FengShuiKoiContext> unitOfWork, ILogger<Fish> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, IFirebaseService firebaseService, IAuthService authService) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _firebaseService = firebaseService;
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

            // Khởi tạo Google FireBase
            string urlImg = string.Empty;
            if (createFishRequest.Image != null && createFishRequest.Image.Length > 0)
            {
                urlImg = await _firebaseService.UploadImage(createFishRequest.Image);
            }

            // Dùng các thuộc tính của object createFishRequest để tạo 1 instance mới cho class fish
            Fish newFish = _mapper.Map<Fish>(createFishRequest);

            //Khai báo theo DB
            newFish.Id = Guid.NewGuid();
            newFish.UrlImg = urlImg;

            ItemType itemType = await _unitOfWork.GetRepository<ItemType>().SingleOrDefaultAsync(
                predicate: x => x.Name.Equals(createFishRequest.ItemTypeName, StringComparison.OrdinalIgnoreCase));

            if (itemType == null) throw new BadHttpRequestException(MessageConstant.ItemTypeMessage.ItemTypeNotFound);

            newFish.ItemTypeId = itemType.Id;

            // Insert the new fish into the repository asynchronously
            await _unitOfWork.GetRepository<Fish>().InsertAsync(newFish);

            // kiểm tra bước xác nhận lưu tiến trình database
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;

            // Khởi tạo object để trả về thông tin
            FishResponse fishResponse = new FishResponse();

            // Check xem đã lưu đc vào DB chưa ?
            if (isSuccessful)
            {
                // Ghi object newFish có các thuộc tình được khao báo phía trên vào Object trả về
                fishResponse = _mapper.Map<FishResponse>(newFish);
            }
            // trả về object
            return fishResponse;
        }

        //CRUD: R ==DONE==
        public async Task<FishResponse> GetFishById(Guid id)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.FishMessage.EmptyFishId);
            Fish fish = await _unitOfWork.GetRepository<Fish>().SingleOrDefaultAsync();
            if (fish == null) throw new BadHttpRequestException(MessageConstant.FishMessage.FishNotFound);
            var fishResponse = _mapper.Map<FishResponse>(fish);
            return fishResponse;
        }

        public async Task<IPaginate<FishResponse>> GetFishes(int page, int size)
        {
            IPaginate<FishResponse> fishes = await _unitOfWork.GetRepository<Fish>().GetPagingListAsync(
            selector: x => new FishResponse
            {
                Id = x.Id,
                Name = x.Name,
                Color = x.Color,
                Size = x.Size,
                Description = x.Description,
                UrlImg = x.UrlImg
            },
            page: page,
            size: size
            );
            return fishes;
        }

        public async Task<string> UpdateFishImage(Guid id, IFormFile imageFile)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.FishMessage.EmptyFishId);
            if (imageFile == null) throw new BadHttpRequestException(MessageConstant.ImageMessage.InvalidImgFile);
            Fish fish = await _unitOfWork.GetRepository<Fish>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            if (fish == null) throw new BadHttpRequestException(MessageConstant.FishMessage.FishNotFound);
            var imageUrl = await _firebaseService.UploadImage(imageFile);
            fish.UrlImg = imageUrl;
            _unitOfWork.GetRepository<Fish>().UpdateAsync(fish);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            if (!isSuccessful) throw new Exception(MessageConstant.ImageMessage.UploadImgFailed);
            return imageUrl;
        }

        public async Task<bool> UpdateFishInfo(Guid id, FishRequest updateFishRequest)
        {
            //Exception nếu người dùng nhập rỗng
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.FishMessage.EmptyFishId);

            //Get a single fish from the repository based on its ID
            Fish fish = await _unitOfWork.GetRepository<Fish>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));

            //check
            if (fish == null) throw new BadHttpRequestException(MessageConstant.FishMessage.FishNotFound);

            //Listing DB field
            fish.Name = string.IsNullOrEmpty(updateFishRequest.Name) ? fish.Name : updateFishRequest.Name;
            fish.Color = string.IsNullOrEmpty(updateFishRequest.Color) ? fish.Color : updateFishRequest.Color;
            fish.Size = string.IsNullOrEmpty(updateFishRequest.Size) ? fish.Size : updateFishRequest.Size;
            fish.Description = string.IsNullOrEmpty(updateFishRequest.Description) ? fish.Description : updateFishRequest.Description;

            //Kiểm tra kết quả tiến trình bất đồng bộ --Thành công-> Trả thông báo thành công về
            _unitOfWork.GetRepository<Fish>().UpdateAsync(fish);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            return isSuccessful;
        }
    }
}