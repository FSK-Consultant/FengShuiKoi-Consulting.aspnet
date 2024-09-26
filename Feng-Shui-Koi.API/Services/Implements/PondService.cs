using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Request.Pond;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.Pond;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class PondService : BaseService<Pond>, IPondService
    {
        private readonly IFirebaseService _firebaseService;
        public PondService(IUnitOfWork<FengShuiKoiContext> unitOfWork, ILogger<Pond> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, IFirebaseService firebaseService) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _firebaseService = firebaseService;
        }



        public async Task<CreatePondResponse> CreatePond(CreatePondRequest createPondRequest)
        { 
            string? UrlImg = null;
            var itemType = await _unitOfWork.GetRepository<ItemType>()
    .SingleOrDefaultAsync(x => x.Name == createPondRequest.ItemType, null, null);
            if (itemType == null)
            {
                throw new KeyNotFoundException("ItemType not found");
            }
            UrlImg = await _firebaseService.UploadImage(createPondRequest.ImageFile);
            Pond newPond = _mapper.Map<Pond>(createPondRequest);
            newPond.Id = Guid.NewGuid();
            _logger.LogInformation($"Create new pond with ID {newPond.Id}");
            newPond.Material = createPondRequest.Material;
            newPond.Shape = createPondRequest.Shape;
            newPond.WaterLevel = createPondRequest.WaterLevel;
            newPond.Description = createPondRequest.Description;
            newPond.UrlImg = UrlImg;
            newPond.ItemTypeId = itemType.Id; // Set the ItemTypeId from the retrieved ItemType
            await _unitOfWork.GetRepository<Pond>().InsertAsync(newPond);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            CreatePondResponse pondResponse = null;

            if (isSuccessful)
            {
                pondResponse = _mapper.Map<CreatePondResponse>(newPond);
            }

            return pondResponse;
        }

        public async Task<GetPondResponse> GetPondById(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadHttpRequestException(MessageConstant.PondMessage.EmptyPondId);
            Pond pond = await _unitOfWork.GetRepository<Pond>().SingleOrDefaultAsync(
                predicate: x => x.Id.Equals(id),
                include: x => x.Include(p => p.ItemType));
            if (pond == null)
                throw new KeyNotFoundException(MessageConstant.PondMessage.PondNotFound);
            var pondResponse = _mapper.Map<GetPondResponse>(pond);
            return pondResponse;
        }


        public async Task<IPaginate<GetPondResponse>> GetPonds(int page, int size)
        {
            IPaginate<GetPondResponse> ponds = await _unitOfWork.GetRepository<Pond>().GetPagingListAsync(
                selector: x => new GetPondResponse
                {
                    Id = x.Id,
                    Material = x.Material,
                    Shape = x.Shape,
                    WaterLevel = x.WaterLevel,
                    Description = x.Description,
                    UrlImg = x.UrlImg,
                    ItemType = x.ItemType.Name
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
            if (updatePondRequest.ImageFile != null)
            {
                string newImageUrl = await _firebaseService.UploadImage(updatePondRequest.ImageFile);
                pond.UrlImg = newImageUrl;
            }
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
    }
}
