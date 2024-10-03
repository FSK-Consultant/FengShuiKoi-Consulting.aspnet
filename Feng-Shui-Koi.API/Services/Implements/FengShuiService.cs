using AutoMapper;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Repository.Interfaces;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class FengShuiService : BaseService<FengShuiService>, IFengShuiService
    {
        public FengShuiService(IUnitOfWork<FskContext> unitOfWork, ILogger<FengShuiService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
        }


    }
}
