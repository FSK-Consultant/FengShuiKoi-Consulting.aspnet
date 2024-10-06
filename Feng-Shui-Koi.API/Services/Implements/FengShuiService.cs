using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.FengShui;
using Feng_Shui_Koi.API.Payload.Response.FengShui;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Repository.Interfaces;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class FengShuiService : BaseService<FengShuiService>, IFengShuiService
    {
        public FengShuiService(IUnitOfWork<FskContext> unitOfWork, ILogger<FengShuiService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _mapper = mapper;
        }

        //public async Task<GetFengShuiResponse> GetFengShuiByElement(GetFengShuiRequest getFengShuiRequest)
        //{
        //    if (getFengShuiRequest.Element == string.Empty) throw new BadHttpRequestException(MessageConstant.FengShuiMessage.EmptyFengShui);
        //    FengShui fengShui = await _unitOfWork.GetRepository<FengShui>().SingleOrDefaultAsync(predicate: x => x.Element == getFengShuiRequest.Element);
        //    if (fengShui == null) throw new KeyNotFoundException(MessageConstant.FengShuiMessage.FengShuiNotFound);
        //    var FengShuiElementResponse = _mapper.Map<GetFengShuiResponse>(fengShui);
        //    return FengShuiElementResponse;
        //}

        public async Task<GetFengShuiResponse> GetFengShuiByElement(String Element)
        {
            if(Element == string.Empty) throw new BadHttpRequestException(MessageConstant.FengShuiMessage.EmptyFengShui);
            FengShui fengShui = await _unitOfWork.GetRepository<FengShui>().SingleOrDefaultAsync(predicate: x => x.Element == Element);
            if (fengShui == null) throw new KeyNotFoundException(MessageConstant.FengShuiMessage.FengShuiNotFound);
            var FengShuiElementResponse = _mapper.Map<GetFengShuiResponse>(fengShui);
            return FengShuiElementResponse;
        }
    }
}
