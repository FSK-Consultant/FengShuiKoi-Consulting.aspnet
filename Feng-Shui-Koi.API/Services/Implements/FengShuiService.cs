using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.FengShui;
using Feng_Shui_Koi.API.Payload.Response.Element;
using Feng_Shui_Koi.API.Payload.Response.FengShui;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class FengShuiService : BaseService<FengShuiService>, IFengShuiService
    {
        public FengShuiService(IUnitOfWork<FskContext> unitOfWork, ILogger<FengShuiService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _mapper = mapper;
        }

        //public async Task<GetFengShuiResponse> GetFengShuiByElement(String Element)
        //{
        //    if (Element == string.Empty) throw new BadHttpRequestException(MessageConstant.FengShuiMessage.EmptyFengShui);
        //    FengShui fengShui = await _unitOfWork.GetRepository<FengShui>().SingleOrDefaultAsync(predicate: x => x.Element == Element);
        //    if (fengShui == null) throw new KeyNotFoundException(MessageConstant.FengShuiMessage.FengShuiNotFound);
        //    var FengShuiElementResponse = _mapper.Map<GetFengShuiResponse>(fengShui);
        //    return FengShuiElementResponse;
        //}

        public async Task<GetFengShuiResponse> GetFengShuiById(Guid Id)
        {
            if(Id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.FengShuiMessage.EmptyFengShui);
            FengShui fengShui = await _unitOfWork.GetRepository<FengShui>().SingleOrDefaultAsync(predicate: x => x.Id == Id);
            if (fengShui == null) throw new KeyNotFoundException(MessageConstant.FengShuiMessage.FengShuiNotFound);
            var FengShuiResponse = _mapper.Map<GetFengShuiResponse>(fengShui);
            return FengShuiResponse;
        }


        public async Task<IPaginate<GetFengShuiResponse>> GetAllFengShui(int page, int size)
        {
            IPaginate<GetFengShuiResponse> AllFengShui = await _unitOfWork.GetRepository<FengShui>().GetPagingListAsync(
            selector: x => new GetFengShuiResponse
            {
                Id = x.Id,
                Element = x.Element,
                Direction = x.Direction,
                Color = x.Color,
                LuckyNumber = x.LuckyNumber,
                Description = x.Description
            },
            page: page,
            size: size
            );
            return AllFengShui;
        }
         public async Task<ElementRespond> GetElementByBirthDate(DateOnly BirthDate)
        {
            int lifePathNumber = BirthDate.Year + BirthDate.Month + BirthDate.Day;
            while (lifePathNumber > 9)
            {
                lifePathNumber = UserService.SumDigits(lifePathNumber);
            }

            LifePath lifePath = await _unitOfWork.GetRepository<LifePath>().SingleOrDefaultAsync(predicate: x => x.LifePathNumber==lifePathNumber);

            if (lifePath == null)
            {
                throw new Exception("LifePath not found");
            }

            FengShui fengShui = await _unitOfWork.GetRepository<FengShui>().SingleOrDefaultAsync(predicate: fs => fs.Id.Equals( lifePath.FengShuiId));

            if (fengShui == null)
            {
                throw new Exception("FengShui not found");
            }

            return new ElementRespond
            {
                Element = fengShui.Element
            };
    }
}
}