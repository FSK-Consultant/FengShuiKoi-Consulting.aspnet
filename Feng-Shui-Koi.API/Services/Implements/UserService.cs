using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.User;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Domain.Paginate;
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

        public async Task<UserResponse> CreateUser(CreateUserRequest createUserRequest)
        {
            var existUser = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: p => p.PhoneNumber.Equals(createUserRequest.PhoneNumber));
            if (existUser != null) throw new BadHttpRequestException(MessageConstant.User.PhoneNumberAlreadyExist);
            _logger.LogInformation($"Create new user account with phone number {createUserRequest.PhoneNumber}");
            User newUser = _mapper.Map<User>(createUserRequest);
            newUser.Id = Guid.NewGuid();
            newUser.Password = PasswordUtil.HashPassword(createUserRequest.Password);
            newUser.FullName = string.IsNullOrEmpty(createUserRequest.FullName) ? "User" : createUserRequest.FullName; 
            newUser.Status = AccountStatus.active.GetDescriptionFromEnum();
            newUser.CreateAt = DateTime.Now;
            newUser.UpdateAt = DateTime.Now;
            newUser.UrlImg = UrlImgConstant.UrlDefaultImg;
            await _unitOfWork.GetRepository<User>().InsertAsync(newUser);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            if (!isSuccessful) throw new BadHttpRequestException(MessageConstant.User.CreateUserFail);
            return _mapper.Map<UserResponse>(newUser);
        }

        public async Task<UserResponse> GetUserById(Guid id)
        {
            if(id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.User.EmptyUserId);
            User user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            return _mapper.Map<UserResponse>(user);
        }

        public async Task<IPaginate<UserResponse>> GetUsers(int page, int size)
        {
            IPaginate<UserResponse> users = await _unitOfWork.GetRepository<User>().GetPagingListAsync(
                selector: x => new UserResponse
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    PhoneNumber = x.PhoneNumber,
                    Email = x.Email,
                    CreateAt = x.CreateAt,
                    UpdateAt = x.UpdateAt,
                    UrlImg = x.UrlImg,
                    Status = x.Status,
                    Gender = x.Gender
                },
                page: page,
                size: size
                );
            return users;
        }

        public async Task<bool> UpdateUserInfo(Guid id, UpdateUserRequest updateUserRequest)
        {
            if(id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.User.EmptyUserId);
            User user =await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            if(user == null) throw new BadHttpRequestException(MessageConstant.User.EmptyUserId);
            user.FullName = string.IsNullOrEmpty(updateUserRequest.FullName) ? user.FullName : updateUserRequest.FullName;
            user.Email = string.IsNullOrEmpty(updateUserRequest.Email) ? user.Email : updateUserRequest.Email;
            user.Gender = string.IsNullOrEmpty(updateUserRequest.Gender) ? user.Gender : updateUserRequest.Gender;
            _unitOfWork.GetRepository<User>().UpdateAsync(user);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            return isSuccessful;
        }
    }
}
