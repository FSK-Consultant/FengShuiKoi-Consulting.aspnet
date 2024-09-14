using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Repository.Interfaces;
using System.Linq.Expressions;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class UserService : BaseService<User>, IUserService
    {
        public UserService(IUnitOfWork<FengShuiKoiContext> unitOfWork, ILogger<User> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
        }

        public async Task<LoginResponse> LoginUser(LoginRequest loginRequest)
        {
            Expression<Func<User, bool>> searchFilter = p =>
               p.PhoneNumber.Equals(loginRequest.LoginKey) &&
               p.Password.Equals(PasswordUtil.HashPassword(loginRequest.Password));

            User user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: searchFilter);
            if(user == null) throw new BadHttpRequestException(MessageConstant.LoginMessage.InvalidUsernameOrPassword);
            LoginResponse loginResponse = new LoginResponse(user.Id, user.FullName, user.Status, user.UrlImg);
            Tuple<string, Guid> guidClaim = new Tuple<string, Guid>("UserId", user.Id);

            var token = JwtUtil.GenerateJwtToken(user, guidClaim);

            loginResponse.AccessToken = token;
            return loginResponse;
        }
    }
}
