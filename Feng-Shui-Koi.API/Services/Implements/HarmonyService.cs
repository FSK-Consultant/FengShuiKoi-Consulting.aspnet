using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.Harmony;
using Feng_Shui_Koi.API.Payload.Response.Harmony;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class HarmonyService : BaseService<Harmony>, IHarmonyService
    {


        public HarmonyService(IUnitOfWork<FskContext> unitOfWork, ILogger<Harmony> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _mapper = mapper;

        /// <summary>
        /// Nhập cá và hồ: Sổ ra Get all hết để admin chọn
        /// Sau đó nhập điểm
        /// </summary>

        //# Request:
        //Fish ID
        //Pond ID
        //Harmony Point
        //Harmony Description

        //# Response:
        //Fish Name
        //Pond Name
        //Harmony Point
        //Harmony Description

        /// <summary>
            // Check if the harmony already exists
        /// Nhập cá và hồ: Sổ ra Get all hết để admin chọn
        /// Sau đó nhập điểm
        /// </summary>

        //# Request:
        //Fish ID
        //Pond ID
        //Harmony Point
        //Harmony Description

        //# Response:
        //Fish Name
        //Pond Name
        //Harmony Point
        //Harmony Description
        public async Task<CreateHarmonyResponse> CreateHarmony(CreateHarmonyRequest createHarmonyRequest)
        {
            // Check if the harmony already exists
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

            var pond = await _unitOfWork.GetRepository<Pond>().SingleOrDefaultAsync(
                predicate: p => p.Id.Equals(createHarmonyRequest.PondId));

            if (pond == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy Pond với ID {createHarmonyRequest.PondId}.");
            }

            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            CreateHarmonyResponse createHarmonyResponse = null;
            if (isSuccessful)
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
                createHarmonyResponse = _mapper.Map<CreateHarmonyResponse>(newHarmony);
                createHarmonyResponse.FishName = fish.Name;
                createHarmonyResponse.PondMaterial = pond.Material;
            }

            return createHarmonyResponse;
        }

        public async Task<GetHarmonyResponse> GetHarmonyById(Guid fishId, Guid pondId)
        {
            if (fishId == Guid.Empty && pondId == Guid.Empty) throw new BadHttpRequestException(MessageConstant.HarmonyMessage.EmptyHarmonyId);
            Harmony harmony = await _unitOfWork.GetRepository<Harmony>().SingleOrDefaultAsync(predicate: get => get.FishId == fishId && get.PondId == pondId);
            if (harmony == null) throw new KeyNotFoundException(MessageConstant.HarmonyMessage.HarmonyNotFound);
            var harmonyResponse = _mapper.Map<GetHarmonyResponse>(harmony);
            return harmonyResponse;
        }


    }
}
