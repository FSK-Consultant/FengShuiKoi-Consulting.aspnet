using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Fish;
using Feng_Shui_Koi.API.Payload.Response.Fish;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class FishService : BaseService<Fish>, IFishService
    {
        private readonly IFirebaseService _firebaseService;
        public FishService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<Fish> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, IFirebaseService firebaseService, IAuthService authService) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _firebaseService = firebaseService;
        }

        public async Task<FishResponse> CreateFish(CreateFishRequest createFishRequest)
        {
            var existFish = await _unitOfWork.GetRepository<Fish>().SingleOrDefaultAsync(predicate: p => p.Name.Equals(createFishRequest.Name));
            if (existFish != null) throw new BadHttpRequestException(MessageConstant.FishMessage.FishNameAlreadyExist);

            var itemType = await _unitOfWork.GetRepository<ItemType>().SingleOrDefaultAsync(predicate: p => p.Name.Equals(ItemTypeEnum.Fish.GetDescriptionFromEnum()));
            if (itemType == null) throw new BadHttpRequestException(MessageConstant.ItemTypeMessage.ItemTypeNotFound);

            _logger.LogInformation($"Create new fish with name {createFishRequest.Name}");

            string urlImg = await _firebaseService.UploadImage(createFishRequest.Image);

            Fish newFish = _mapper.Map<Fish>(createFishRequest);

            newFish.Id = Guid.NewGuid();
            newFish.UrlImg = urlImg;
            newFish.ItemTypeId = itemType.Id;

            await _unitOfWork.GetRepository<Fish>().InsertAsync(newFish);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            FishResponse fishResponse = new FishResponse();

            if (isSuccessful)
            {
                fishResponse = _mapper.Map<FishResponse>(newFish);
            }
            return fishResponse;
        }

        public async Task<FishResponse> GetFishById(Guid id)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.FishMessage.EmptyFishId);
            Fish fish = await _unitOfWork.GetRepository<Fish>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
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

        public async Task<bool> UpdateFishInfo(Guid id, UpdateFishRequest updateFishRequest)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.FishMessage.EmptyFishId);
            Fish fish = await _unitOfWork.GetRepository<Fish>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            if (fish == null) throw new BadHttpRequestException(MessageConstant.FishMessage.FishNotFound);
            fish.Name = string.IsNullOrEmpty(updateFishRequest.Name) ? fish.Name : updateFishRequest.Name;
            fish.Color = string.IsNullOrEmpty(updateFishRequest.Color) ? fish.Color : updateFishRequest.Color;
            fish.Size = string.IsNullOrEmpty(updateFishRequest.Size) ? fish.Size : updateFishRequest.Size;
            fish.Description = string.IsNullOrEmpty(updateFishRequest.Description) ? fish.Description : updateFishRequest.Description;
            _unitOfWork.GetRepository<Fish>().UpdateAsync(fish);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            return isSuccessful;
        }

        public async Task<bool> DeleteFishById(Guid id)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.FishMessage.EmptyFishId);
            
            Fish fish = await _unitOfWork.GetRepository<Fish>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            if (fish == null) throw new KeyNotFoundException(MessageConstant.FishMessage.FishNotFound);

            Harmony harmony = await _unitOfWork.GetRepository<Harmony>().SingleOrDefaultAsync(predicate: x => x.FishId.Equals(id));
            if (harmony != null) throw new BadHttpRequestException(MessageConstant.FishMessage.ExistedInHarmony);

            _unitOfWork.GetRepository<Fish>().DeleteAsync(fish);
           
            bool isSuccessfull = await _unitOfWork.CommitAsync() > 0;

            if (!isSuccessfull) throw new Exception(MessageConstant.FishMessage.DeleteFishFailed);
            return isSuccessfull;
        }
    }
}