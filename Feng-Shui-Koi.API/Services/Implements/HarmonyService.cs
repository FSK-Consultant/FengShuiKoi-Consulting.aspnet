using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.Harmony;
using Feng_Shui_Koi.API.Payload.Response.Harmony;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class HarmonyService : BaseService<Harmony>, IHarmonyService
    {
        //public HarmonyService(IUnitOfWork<FengShuiKoiContext> unitOfWork, ILogger<Harmony> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)

        public HarmonyService(IUnitOfWork<FskContext> unitOfWork, ILogger<Harmony> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
        }


        /// <summary>
        /// CREATE HARMONY | ADMIN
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

            // Map the request to a new Harmony object
            Harmony newHarmony = _mapper.Map<Harmony>(createHarmonyRequest);
            newHarmony.Id = Guid.NewGuid();
            newHarmony.Description = createHarmonyRequest.Description;
            newHarmony.FishId = createHarmonyRequest.FishId;
            newHarmony.PondId = createHarmonyRequest.PondId;

            // Thêm harmony mới vào repository
            await _unitOfWork.GetRepository<Harmony>().InsertAsync(newHarmony);

            // Truy vấn đối tượng Fish bằng FishId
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

        /// <summary>
        /// READ HARMONY | USER
        /// Get bảng Harmony
        /// Yêu cầu user nhập vào FishID PondID (combo box)
        /// </summary>

        //#Request:
        //Fish ID
        //Pond ID

        //#Respone:
        //Harmony Point
        //Harmony Description

        //public async Task<GetHarmonyResponse> GetHarmony(GetHarmonyRequest getHarmonyRequest)
        //{

        //}




    }
}
