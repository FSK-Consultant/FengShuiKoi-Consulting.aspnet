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

        public Task<GetHarmonyResponse> GetHarmony(GetHarmonyRequest getHarmonyRequest)
        {
            throw new NotImplementedException();
        }

        public async Task<IPaginate<GetHarmonyResponse>> GetHarmonys(string? status, int page, int size)
        {
            IPaginate<GetHarmonyResponse> harmonys = await _unitOfWork.GetRepository<Harmony>().GetPagingListAsync(
                selector: x => new GetHarmonyResponse
                {
                    Id = x.Id,
                    FishId = x.FishId,
                    PondId = x.PondId,
                    Point = x.Point,
                    Description = x.Description,
                },
                //predicate: x => string.IsNullOrEmpty(status) || x.Status.Equals(status),
                //include: x => x.Include(x => x.Fish).Include(x => x.Pond),
                //orderBy: x => x.OrderByDescending(x => x.Point),
                page: page,
                size: size);
        }




    }
}
