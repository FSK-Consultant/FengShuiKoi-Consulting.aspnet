using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.Consulting;
using Feng_Shui_Koi.API.Payload.Response.Consulting;
using Feng_Shui_Koi.API.Payload.Response.Fish;
using Feng_Shui_Koi.API.Payload.Response.Pond;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class ConsultingService : BaseService<ConsultingService>, IConsultingService
    {
        public ConsultingService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<ConsultingService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
        }

        public async Task<ConsultingResponse> CreateConsulting(CreateConsultingRequest createConsultingRequest)
        {
            var consulting = await _unitOfWork.GetRepository<Consulting>().SingleOrDefaultAsync(predicate: x => x.FengShuiId.Equals(createConsultingRequest.FengShuiId));
            if (consulting != null) throw new BadHttpRequestException(MessageConstant.ConsultingMessage.ConsultingExist);
            var newConsulting = _mapper.Map<Consulting>(createConsultingRequest);
            newConsulting.Id = Guid.NewGuid();

            var fishes = await _unitOfWork.GetRepository<Fish>()
                .GetListAsync(predicate: x => createConsultingRequest.ItemIds.Contains(x.Id));
            var ponds = await _unitOfWork.GetRepository<Pond>()
                .GetListAsync(predicate: x => createConsultingRequest.ItemIds.Contains(x.Id));

            foreach (var fish in fishes)
            {
                newConsulting.ConsultingDetails.Add(new ConsultingDetail
                {
                    Id = Guid.NewGuid(),
                    ItemId = fish.Id,
                    ItemTypeId = fish.ItemTypeId,
                    ConsultingId = newConsulting.Id
                });
            }

            foreach (var pond in ponds)
            {
                newConsulting.ConsultingDetails.Add(new ConsultingDetail
                {
                    Id = Guid.NewGuid(),
                    ItemId = pond.Id,
                    ItemTypeId = pond.ItemTypeId,
                    ConsultingId = newConsulting.Id
                });
            }
            await _unitOfWork.GetRepository<Consulting>().InsertAsync(newConsulting);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            ConsultingResponse consultingResponse = null;
            if (isSuccessful)
            {
                consultingResponse = _mapper.Map<ConsultingResponse>(newConsulting);
                consultingResponse.Fishes = _mapper.Map<List<FishResponse>>(fishes);
                consultingResponse.Ponds = _mapper.Map<List<PondResponse>>(ponds);
            }
            return consultingResponse;
        }


        public async Task<ConsultingResponse> GetConsultingByFengShuiId(Guid id)
        {
            var consulting = await _unitOfWork.GetRepository<Consulting>().SingleOrDefaultAsync(
                predicate: x => x.FengShuiId.Equals(id),
                include: x => x.Include(x => x.ConsultingDetails)
            );

            if (consulting == null) throw new KeyNotFoundException(MessageConstant.ConsultingMessage.ConsultingNotFound);
            var itemIds = consulting.ConsultingDetails.Select(cd => cd.ItemId).ToList();
            return await GetListDetail(consulting, itemIds);
        }

        public async Task<ConsultingResponse> GetListDetail(Consulting consulting, List<Guid> itemIds)
        {

            var fishes = await _unitOfWork.GetRepository<Fish>()
                .GetListAsync(predicate: x => itemIds.Contains(x.Id));

            var ponds = await _unitOfWork.GetRepository<Pond>()
                .GetListAsync(predicate: x => itemIds.Contains(x.Id));

            ConsultingResponse consultingResponse = _mapper.Map<ConsultingResponse>(consulting);
            consultingResponse.Fishes = _mapper.Map<List<FishResponse>>(fishes);
            consultingResponse.Ponds = _mapper.Map<List<PondResponse>>(ponds);
            return consultingResponse;

        }
    }
}
