using AutoMapper;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Repository.Interfaces;

namespace Feng_Shui_Koi.API.Services
{
    public abstract class BaseService<T> where T : class
    {
        protected IUnitOfWork<PhongthuyContext> _unitOfWork;
        protected ILogger<T> _logger;
        protected IMapper _mapper;
        protected IHttpContextAccessor _httpContextAccessor;

        public BaseService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<T> logger, IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

    }
}
