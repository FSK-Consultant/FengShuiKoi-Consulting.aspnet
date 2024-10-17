using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.Harmony;
using Feng_Shui_Koi.API.Payload.Response.Harmony;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class HarmonyService : BaseService<Harmony>, IHarmonyService
    {
        public HarmonyService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<Harmony> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _mapper = mapper;
        }

        public async Task<CreateHarmonyResponse> CreateHarmony(CreateHarmonyRequest createHarmonyRequest)
        {
            var existHarmony = await _unitOfWork.GetRepository<Harmony>().SingleOrDefaultAsync(
                predicate: p => p.FishId.Equals(createHarmonyRequest.FishId) && p.PondId.Equals(createHarmonyRequest.PondId));
            if (existHarmony != null)
            {
                throw new BadHttpRequestException(MessageConstant.HarmonyMessage.HarmonyAlreadyExist);
            }

            _logger.LogInformation($"Create new harmony with fish id {createHarmonyRequest.FishId} and pond id {createHarmonyRequest.PondId}");

            Harmony newHarmony = _mapper.Map<Harmony>(createHarmonyRequest);
            newHarmony.Id = Guid.NewGuid();
            newHarmony.Description = createHarmonyRequest.Description;
            newHarmony.FishId = createHarmonyRequest.FishId;
            newHarmony.PondId = createHarmonyRequest.PondId;

            await _unitOfWork.GetRepository<Harmony>().InsertAsync(newHarmony);

            var fish = await _unitOfWork.GetRepository<Fish>().SingleOrDefaultAsync(
                predicate: f => f.Id.Equals(createHarmonyRequest.FishId));

            if (fish == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy Fish với ID {createHarmonyRequest.FishId}.");
            }

            // Truy vấn đối tượng Pond bằng PondId
            var pond = await _unitOfWork.GetRepository<Pond>().SingleOrDefaultAsync(
                predicate: p => p.Id.Equals(createHarmonyRequest.PondId));

            if (pond == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy Pond với ID {createHarmonyRequest.PondId}.");
            }

            // Lưu thay đổi
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            CreateHarmonyResponse createHarmonyResponse = null;
            if (isSuccessful)
            {
                // Ánh xạ kết quả và thêm tên Fish và Pond
                createHarmonyResponse = _mapper.Map<CreateHarmonyResponse>(newHarmony);
                createHarmonyResponse.FishName = fish.Name;
                createHarmonyResponse.PondMaterial = pond.Material;
            }

            return createHarmonyResponse;
        }

        public async Task<GetHarmonyResponse> GetHarmonyById(Guid fishId, Guid pondId)
        {
            if (pondId == Guid.Empty) throw new BadHttpRequestException(MessageConstant.HarmonyMessage.EmptyPondId);
            if (fishId == Guid.Empty) throw new BadHttpRequestException(MessageConstant.HarmonyMessage.EmptyFishId);
            _logger.LogInformation($"GetHarmonyById started with fishId: {fishId} and pondId: {pondId}");

            Harmony harmony = await _unitOfWork.GetRepository<Harmony>().SingleOrDefaultAsync(
                predicate: get => get.FishId == fishId && get.PondId == pondId,
                include: query => query.Include(h => h.Fish).Include(h => h.Pond));

            if (harmony == null)
            {
                _logger.LogWarning($"No harmony found for fishId: {fishId} and pondId: {pondId}");
                throw new KeyNotFoundException(MessageConstant.HarmonyMessage.HarmonyNotFound);
            }
            var harmonyResponse = _mapper.Map<GetHarmonyResponse>(harmony);
            _logger.LogInformation($"GetHarmonyById successfully found and mapped harmony for fishId: {fishId} and pondId: {pondId}");
            return harmonyResponse;
        }

        public async Task<IPaginate<GetHarmonyResponse>> GetHarmonies(int page, int size)
        {
            IPaginate<GetHarmonyResponse> harmonies = await _unitOfWork.GetRepository<Harmony>().GetPagingListAsync(
                selector: x => new GetHarmonyResponse
                {
                    Id = x.Id,
                    FishId = x.FishId,
                    PondId = x.PondId,
                    Point = x.Point,
                    Description = x.Description,
                },
                page: page,
                size: size
                );
            return harmonies;
        }

        //public async Task<bool> UpdateHarmonyInfo(Guid fishId, Guid pondId, UpdateHarmonyRequest updateHarmonyRequest)
        //{
        //    if (fishId == Guid.Empty && pondId == Guid.Empty) throw new BadHttpRequestException(MessageConstant.HarmonyMessage.EmptyHarmonyId);
        //    Harmony harmony = await _unitOfWork.GetRepository<Harmony>().SingleOrDefaultAsync(predicate: x => x.FishId.Equals(fishId) && x.PondId.Equals(pondId));
        //    if (harmony == null) throw new KeyNotFoundException(MessageConstant.HarmonyMessage.HarmonyNotFound);
        //    harmony.Point = updateHarmonyRequest.Point;
        //    harmony.Description = updateHarmonyRequest.Description;
        //    _unitOfWork.GetRepository<Harmony>().UpdateAsync(harmony);
        //    return await _unitOfWork.CommitAsync() > 0;
        //}

        public async Task<bool> DeleteHarmonyById(Guid fishId, Guid pondId)
        {
            if (fishId == Guid.Empty && pondId == Guid.Empty) throw new BadHttpRequestException(MessageConstant.HarmonyMessage.EmptyHarmonyId);
            _logger.LogInformation($"Delete harmony with fish id {fishId} and pond id {pondId}");

            Harmony harmony = await _unitOfWork.GetRepository<Harmony>().SingleOrDefaultAsync(
                predicate: get => get.FishId == fishId && get.PondId == pondId,
                include: query => query.Include(h => h.Fish).Include(h => h.Pond));

            if (harmony == null)
            {
                _logger.LogWarning($"No harmony found for fishId: {fishId} and pondId: {pondId}");
                throw new KeyNotFoundException(MessageConstant.HarmonyMessage.HarmonyNotFound);
            }
            _unitOfWork.GetRepository<Harmony>().DeleteAsync(harmony);
            _logger.LogInformation($"Delete harmony with fish id {fishId} and pond id {pondId}");
            return await _unitOfWork.CommitAsync() > 0;
        }
    }
}