using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request;
using Feng_Shui_Koi.API.Payload.Request.User;
using Feng_Shui_Koi.API.Payload.Response;
using Feng_Shui_Koi.API.Payload.Response.User;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class UserService : BaseService<User>, IUserService
    {
        private readonly IFirebaseService _firebaseService;
        public UserService(IUnitOfWork<FengShuiKoiContext> unitOfWork, ILogger<User> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, IFirebaseService firebaseService) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _firebaseService = firebaseService;
        }

        public async Task<LoginResponse> Login(LoginRequest loginRequest)
        {
            Expression<Func<User, bool>> searchFilter = p =>
               p.PhoneNumber.Equals(loginRequest.UserId) &&
               p.Password.Equals(PasswordUtil.HashPassword(loginRequest.Password));

            User user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: searchFilter);
            if(user == null) throw new BadHttpRequestException(MessageConstant.LoginMessage.InvalidUsernameOrPassword);
            LoginResponse loginResponse = new LoginResponse(user.Id, user.FullName, user.Status, user.UrlImg, user.Role);
            Tuple<string, Guid> guidClaim = new Tuple<string, Guid>("UserId", user.Id);
            var token = JwtUtil.GenerateJwtToken(user, guidClaim);
            loginResponse.AccessToken = token;  
            return loginResponse;
        }

        public async Task<CreateUserResponse> CreateUser(CreateUserRequest createUserRequest)
        {
            var existUser = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: p => p.PhoneNumber.Equals(createUserRequest.PhoneNumber));
            if (existUser != null) throw new BadHttpRequestException(MessageConstant.UserMessage.PhoneNumberAlreadyExist);
            _logger.LogInformation($"Create new user account with phone number {createUserRequest.PhoneNumber}");
            User newUser = _mapper.Map<User>(createUserRequest);
            newUser.Id = Guid.NewGuid();
            newUser.Password = PasswordUtil.HashPassword(createUserRequest.Password);
            newUser.FullName = string.IsNullOrEmpty(createUserRequest.FullName) ? "User" : createUserRequest.FullName; 
            newUser.Role = RoleEnum.User.GetDescriptionFromEnum();
            newUser.Status = AccountStatus.Active.GetDescriptionFromEnum();
            newUser.CreateAt = DateTime.UtcNow.AddHours(7);
            newUser.UpdateAt = DateTime.UtcNow.AddHours(7);
            newUser.UrlImg = UrlImgConstant.UrlDefaultImg;
            int total = newUser.Birthdate.Day + newUser.Birthdate.Month + newUser.Birthdate.Year;
            while (total >= 10)
            {
                total = SumDigits(total);
            }
            LifePath lifePath = await _unitOfWork.GetRepository<LifePath>().SingleOrDefaultAsync(predicate: x => x.LifePathNumber == total);
            if (lifePath == null) throw new BadHttpRequestException(MessageConstant.LifePathMessage.LifePathNotFound);
            newUser.FengShuiId = lifePath.FengShuiId;
            await _unitOfWork.GetRepository<User>().InsertAsync(newUser);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            CreateUserResponse userResponse = null;
            if (isSuccessful)
            {
                userResponse = _mapper.Map<CreateUserResponse>(newUser);
            }
            return userResponse;
        }


        static int SumDigits(int number)
        {
            int sum = 0;
            while (number > 0)
            {
                sum += number % 10;
                number /= 10;
            }
            return sum;
        }

        public async Task<GetUserResponse> GetUserById(Guid id)
        {
            if(id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.UserMessage.EmptyUserId);
            User user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(
                predicate: x => x.Id.Equals(id),
                include: x => x.Include(x => x.FengShui));
            if(user == null) throw new KeyNotFoundException(MessageConstant.UserMessage.UserNotFound);
            var userResponse = _mapper.Map<GetUserResponse>(user);
            userResponse.FengShui = user.FengShui.Element;
            return userResponse;
        }

        public async Task<IPaginate<GetUserResponse>> GetUsers(int page, int size)
        {
            IPaginate<GetUserResponse> users = await _unitOfWork.GetRepository<User>().GetPagingListAsync(
                selector: x => new GetUserResponse
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    PhoneNumber = x.PhoneNumber,
                    Email = x.Email,
                    CreateAt = x.CreateAt,
                    UpdateAt = x.UpdateAt,
                    UrlImg = x.UrlImg,
                    Status = x.Status,
                    Birthdate = x.Birthdate.ToString(),
                    Role = x.Role,
                    Gender = x.Gender
                },
                page: page,
                size: size
                );
            return users;
        }

        public async Task<bool> UpdateUserInfo(Guid id, UpdateUserRequest updateUserRequest)
        {
            if(id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.UserMessage.EmptyUserId);
            User user =await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            if(user == null) throw new KeyNotFoundException(MessageConstant.UserMessage.UserNotFound);
            user.FullName = string.IsNullOrEmpty(updateUserRequest.FullName) ? user.FullName : updateUserRequest.FullName;
            user.Email = string.IsNullOrEmpty(updateUserRequest.Email) ? user.Email : updateUserRequest.Email;
            user.Gender = string.IsNullOrEmpty(updateUserRequest.Gender) ? user.Gender : updateUserRequest.Gender;
            user.Birthdate = string.IsNullOrEmpty(updateUserRequest.BirthDate) ? user.Birthdate : DateOnly.Parse(updateUserRequest.BirthDate);
            user.UpdateAt = DateTime.UtcNow.AddHours(7);
            _unitOfWork.GetRepository<User>().UpdateAsync(user);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            return isSuccessful;
        }

        public async Task<string> UpdateUserImage(Guid id, IFormFile imageFile)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.UserMessage.EmptyUserId);
            if (imageFile == null || imageFile.Length <= 0) throw new BadHttpRequestException(MessageConstant.ImageMessage.InvalidImgFile);
            User user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            if (user == null) throw new KeyNotFoundException(MessageConstant.UserMessage.UserNotFound);
            var imageUrl = await _firebaseService.UploadImage(imageFile);
            user.UrlImg = imageUrl;
            _unitOfWork.GetRepository<User>().UpdateAsync(user);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            if (!isSuccessful) throw new Exception(MessageConstant.ImageMessage.UploadImgFailed);
            return imageUrl;
        }
    }
}
