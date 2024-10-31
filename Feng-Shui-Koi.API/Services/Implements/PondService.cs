using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Pond;
using Feng_Shui_Koi.API.Payload.Response.Pond;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Feng_Shui_Koi.API.Services.Implements
{
    public class PondService : BaseService<PondService>, IPondService
    {
        private readonly IFirebaseService _firebaseService;
        public PondService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<PondService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, IFirebaseService firebaseService) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _firebaseService = firebaseService;
        }

        public async Task<PondResponse> CreatePond(CreatePondRequest createPondRequest)
        {

            ItemType itemType = await _unitOfWork.GetRepository<ItemType>().SingleOrDefaultAsync(predicate: x => x.Name.Equals(ItemTypeEnum.Pond.GetDescriptionFromEnum()));
            if (itemType == null) throw new KeyNotFoundException(MessageConstant.PondMessage.ItemtypeNotFound);

            string? urlImg = null;

            urlImg = await _firebaseService.UploadImage(createPondRequest.Image);
            _logger.LogInformation($"Create new pond with Description {createPondRequest.Description}");
            Pond newPond = _mapper.Map<Pond>(createPondRequest);
            newPond.Id = Guid.NewGuid();
            newPond.UrlImg = urlImg;
            newPond.ItemTypeId = itemType.Id;

            await _unitOfWork.GetRepository<Pond>().InsertAsync(newPond);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            PondResponse pondResponse = null;
            if (isSuccessful)
            {
                pondResponse = _mapper.Map<PondResponse>(newPond);
            }
            return pondResponse;
        }

        public async Task<PondResponse> GetPondById(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadHttpRequestException(MessageConstant.PondMessage.EmptyPondId);
            Pond pond = await _unitOfWork.GetRepository<Pond>().SingleOrDefaultAsync(
                predicate: x => x.Id.Equals(id),
                include: x => x.Include(p => p.ItemType));
            if (pond == null)
                throw new KeyNotFoundException(MessageConstant.PondMessage.PondNotFound);
            var pondResponse = _mapper.Map<PondResponse>(pond);
            return pondResponse;
        }

        public async Task<IPaginate<PondResponse>> GetPonds(int page, int size)
        {
            IPaginate<PondResponse> ponds = await _unitOfWork.GetRepository<Pond>().GetPagingListAsync(
                selector: x => new PondResponse
                {
                    Id = x.Id,
                    Material = x.Material,
                    Shape = x.Shape,
                    WaterLevel = x.WaterLevel,
                    Description = x.Description,
                    UrlImg = x.UrlImg,
                },
                page: page,
                size: size
            );
            return ponds;
        }

        public async Task<bool> UpdatePondInfo(Guid id, UpdatePondRequest updatePondRequest)
        {
            if (id == Guid.Empty)
                throw new BadHttpRequestException(MessageConstant.PondMessage.EmptyPondId);

            Pond pond = await _unitOfWork.GetRepository<Pond>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            if (pond == null)
                throw new KeyNotFoundException(MessageConstant.PondMessage.PondNotFound);

            pond.Material = string.IsNullOrEmpty(updatePondRequest.Material) ? pond.Material : updatePondRequest.Material;
            pond.Shape = string.IsNullOrEmpty(updatePondRequest.Shape) ? pond.Shape : updatePondRequest.Shape;
            pond.WaterLevel = string.IsNullOrEmpty(updatePondRequest.WaterLevel) ? pond.WaterLevel : updatePondRequest.WaterLevel;
            pond.Description = string.IsNullOrEmpty(updatePondRequest.Description) ? pond.Description : updatePondRequest.Description;
            _unitOfWork.GetRepository<Pond>().UpdateAsync(pond);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            return isSuccessful;
        }

        public async Task<string> UpdatePondImage(Guid id, IFormFile imageFile)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.PondMessage.EmptyPondId);
            if (imageFile == null || imageFile.Length <= 0) throw new BadHttpRequestException(MessageConstant.ImageMessage.InvalidImgFile);
            Pond Pond = await _unitOfWork.GetRepository<Pond>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            if (Pond == null) throw new KeyNotFoundException(MessageConstant.PondMessage.PondNotFound);
            var imageUrl = await _firebaseService.UploadImage(imageFile);
            Pond.UrlImg = imageUrl;
            _unitOfWork.GetRepository<Pond>().UpdateAsync(Pond);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            if (!isSuccessful)
            {
                throw new Exception(MessageConstant.ImageMessage.UploadImgFailed);
            }
            return imageUrl;
        }

        public async Task<bool> DeletePondById(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadHttpRequestException(MessageConstant.PondMessage.EmptyPondId);
            var pond = await _unitOfWork.GetRepository<Pond>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            if (pond == null)
                throw new KeyNotFoundException(MessageConstant.PondMessage.PondNotFound);
            var harmony = await _unitOfWork.GetRepository<Harmony>().SingleOrDefaultAsync(predicate: x => x.PondId.Equals(id));
            if (harmony != null)
                throw new BadHttpRequestException(MessageConstant.PondMessage.ExistedInHarmony);
            _unitOfWork.GetRepository<Pond>().DeleteAsync(pond);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            if (!isSuccessful)
                throw new Exception(MessageConstant.PondMessage.DeletePondFailed);
            return isSuccessful;
        }
    }
}
