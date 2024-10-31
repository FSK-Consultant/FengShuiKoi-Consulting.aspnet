using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Advertising;
using Feng_Shui_Koi.API.Payload.Response.Advertising;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;
using Hangfire;
using Microsoft.EntityFrameworkCore;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class AdvertisingService : BaseService<AdvertisingService>, IAdvertisingService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IBackgroundJobClient _backgroundJobClient;
        public AdvertisingService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<AdvertisingService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, IFirebaseService firebaseService, IBackgroundJobClient backgroundJobClient) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _firebaseService = firebaseService;
            _backgroundJobClient = backgroundJobClient;
        }

        public async Task<CreateAdvertisingResponse> CreateAdvertising(CreateAdvertisingRequest createAdvertisingRequest)
        {
            var user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: p => p.Id.Equals(createAdvertisingRequest.UserId));
            if (user == null) throw new BadHttpRequestException(MessageConstant.UserMessage.UserNotFound);
            var itemType = await _unitOfWork.GetRepository<ItemType>().SingleOrDefaultAsync(predicate: p => p.Name.Equals(createAdvertisingRequest.ItemTypeName));
            if (itemType == null) throw new BadHttpRequestException(MessageConstant.ItemTypeMessage.ItemTypeNotFound);
            string urlImg = null;
            urlImg = await _firebaseService.UploadImage(createAdvertisingRequest.Image);
            Advertising advertising = _mapper.Map<Advertising>(createAdvertisingRequest);
            advertising.Id = Guid.NewGuid();
            advertising.CreateAt = DateTime.UtcNow.AddHours(7);
            advertising.UpdateAt = DateTime.UtcNow.AddHours(7);
            advertising.ExpiredAt = DateTime.UtcNow.AddHours(7);
            advertising.Status = AdvertisingStatus.Draft.GetDescriptionFromEnum();
            advertising.UrlImg = urlImg;
            advertising.UserId = user.Id;

            await _unitOfWork.GetRepository<Advertising>().InsertAsync(advertising);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            CreateAdvertisingResponse advertisingResponse = null;
            if (isSuccessful)
            {
                advertisingResponse = _mapper.Map<CreateAdvertisingResponse>(advertising);
            }
            return advertisingResponse;
        }

        public async Task<GetAdvertisingResponse> GetAdvertisingById(Guid id)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.AdvertisingMessage.EmptyAdvertisingId);
            var advertising = await _unitOfWork.GetRepository<Advertising>().SingleOrDefaultAsync(
                predicate: p => p.Id.Equals(id),
                include: x => x.Include(x => x.PaymentPlan));
            if (advertising == null) throw new KeyNotFoundException(MessageConstant.AdvertisingMessage.AdvertisingNotFound);
            var advertisingResponse = _mapper.Map<GetAdvertisingResponse>(advertising);
            advertisingResponse.PaymentPlanName = advertising.PaymentPlan.Name;
            return advertisingResponse;
        }

        public async Task<IPaginate<GetAdvertisingResponse>> GetAdvertisings(string? oderBy, string? itemType, string? status, int page, int size)
        {
            IPaginate<GetAdvertisingResponse> advertisings = await _unitOfWork.GetRepository<Advertising>().GetPagingListAsync(
                selector: x => new GetAdvertisingResponse
                {
                    Id = x.Id,
                    Description = x.Description,
                    UrlImg = x.UrlImg,
                    Price=x.Price,
                    Title = x.Title,
                    CreateAt = x.CreateAt,
                    UpdateAt = x.UpdateAt,
                    ExpiredAt = x.ExpiredAt,
                    Status = x.Status,
                    PaymentPlanName = x.PaymentPlan.Name,
                    ItemTypeName = x.ItemTypeName,
                    UserName = x.User.FullName,
                    UserId = x.UserId
                },
                predicate: x => (string.IsNullOrEmpty(itemType) || x.ItemTypeName.Equals(itemType)) &&
                                (string.IsNullOrEmpty(status) || x.Status.Equals(status)),
                page: page,
                size: size,
                include: x => x.Include(x => x.PaymentPlan)
            );
            return advertisings;
        }

        public async Task<IPaginate<GetAdvertisingResponse>> GetAdvertisingByUserId(string? status, Guid userId, int page, int size)
        {
            if (userId == Guid.Empty) throw new BadHttpRequestException(MessageConstant.AdvertisingMessage.EmptyUserId);

            IPaginate<GetAdvertisingResponse> advertisings = await _unitOfWork.GetRepository<Advertising>().GetPagingListAsync(
                selector: x => new GetAdvertisingResponse
                {
                    Id = x.Id,
                    Description = x.Description,
                    CreateAt = x.CreateAt,
                    Price = x.Price,
                    Title = x.Title,
                    UpdateAt = x.UpdateAt,
                    UrlImg = x.UrlImg,
                    ExpiredAt = x.ExpiredAt,
                    Status = x.Status,
                    ItemTypeName = x.ItemTypeName,
                    UserId = x.UserId,
                    UserName = x.User.FullName,
                    PaymentPlanName = x.PaymentPlan.Name
                },
                predicate: x => (x.UserId.Equals(userId) && string.IsNullOrEmpty(status)) || (x.UserId.Equals(userId) && x.Status.Equals(status)),
                page: page,
                size: size,
                include: x => x.Include(x => x.PaymentPlan)
            );
            return advertisings;
        }

        public async Task<bool> UpdateAdvertising(Guid id, UpdateAdvertisingRequest updateAdvertisingRequest)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.AdvertisingMessage.EmptyAdvertisingId);
            var advertising = await _unitOfWork.GetRepository<Advertising>().SingleOrDefaultAsync(
                predicate: p => p.Id.Equals(id),
                include: x => x.Include(x => x.PaymentPlan));
            if (advertising == null) throw new KeyNotFoundException(MessageConstant.AdvertisingMessage.AdvertisingNotFound);
            if(updateAdvertisingRequest.Status != null)
            {
                switch (updateAdvertisingRequest.Status)
                {
                    case "Pending":
                        advertising.Status = AdvertisingStatus.Pending.GetDescriptionFromEnum();
                        advertising.UpdateAt = DateTime.UtcNow.AddHours(7);
                        break;
                    case "Approved":
                        advertising.Status = AdvertisingStatus.Approved.GetDescriptionFromEnum();
                        advertising.UpdateAt = DateTime.UtcNow.AddHours(7);
                        advertising.ExpiredAt = DateTime.UtcNow.AddHours(7).AddDays(advertising.PaymentPlan.ExpiredDay);
                        _backgroundJobClient.Schedule(() => UpdateAdvertising(advertising.Id,
                            new UpdateAdvertisingRequest { Status = AdvertisingStatus.Expired.GetDescriptionFromEnum() }),
                            TimeSpan.FromDays(advertising.PaymentPlan.ExpiredDay));
                        break;
                    case "Rejected":
                        advertising.Status = AdvertisingStatus.Rejected.GetDescriptionFromEnum();
                        advertising.UpdateAt = DateTime.UtcNow.AddHours(7);
                        break;
                    case "Expired":
                        advertising.Status = AdvertisingStatus.Expired.GetDescriptionFromEnum();
                        advertising.UpdateAt = DateTime.UtcNow.AddHours(7);
                        break;
                }
            }

            if(updateAdvertisingRequest.PaymentPlanId != null)
            {
                var paymentPlan = await _unitOfWork.GetRepository<PaymentPlan>().SingleOrDefaultAsync(predicate: p => p.Id.Equals(updateAdvertisingRequest.PaymentPlanId));
                if(paymentPlan == null) throw new BadHttpRequestException(MessageConstant.PaymentPlanMessage.PaymentPlanNotFound);
                advertising.PaymentPlanId = updateAdvertisingRequest.PaymentPlanId.Value;
                advertising.PaymentPlan = paymentPlan;
            }

            _unitOfWork.GetRepository<Advertising>().UpdateAsync(advertising);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            return isSuccessful;
        }

        public async Task<AdvertisingDailyReport> GetDailyReport(DateOnly date)
        {
            if (date > DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)))
                throw new BadHttpRequestException(MessageConstant.AdvertisingMessage.ReportDateIsInFuture);
            var allPosts = await _unitOfWork.GetRepository<Advertising>()
                .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date);

            var draftPosts = await _unitOfWork.GetRepository<Advertising>()
                .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date && x.Status == AdvertisingStatus.Draft.GetDescriptionFromEnum());

            var pendingPosts = await _unitOfWork.GetRepository<Advertising>()
                .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date && x.Status == AdvertisingStatus.Pending.GetDescriptionFromEnum());

            var approvedPosts = await _unitOfWork.GetRepository<Advertising>()
                .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date && x.Status == AdvertisingStatus.Approved.GetDescriptionFromEnum());

            var rejectedPosts = await _unitOfWork.GetRepository<Advertising>()
                .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date && x.Status == AdvertisingStatus.Rejected.GetDescriptionFromEnum());

            var expiredPosts = await _unitOfWork.GetRepository<Advertising>()
                .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date && x.Status == AdvertisingStatus.Expired.GetDescriptionFromEnum());

            return new AdvertisingDailyReport
            {
                Date = date,
                AllPosts = allPosts,
                DraftPosts = draftPosts,
                PendingPosts = pendingPosts,
                ApprovedPosts = approvedPosts,
                RejectedPosts = rejectedPosts,
                ExpiredPosts = expiredPosts,
            };
        }

        public async Task<AdvertisingReport> CombinedRangeReport(DateOnly startDate, DateOnly endDate)
        {
            DateOnly currentDate = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
            if (startDate > endDate)
                throw new BadHttpRequestException(MessageConstant.AdvertisingMessage.StartDateIsGreaterThanEndDate);
            if (startDate > currentDate || endDate > currentDate)
                throw new BadHttpRequestException(MessageConstant.AdvertisingMessage.ReportDateIsInFuture);

            int totalAllPosts = 0;
            int totalDraftPosts = 0;
            int totalPendingPosts = 0;
            int totalApprovedPosts = 0;
            int totalRejectedPosts = 0;
            int totalExpiredPosts = 0;


            for (DateOnly date = startDate; date <= endDate; date = date.AddDays(1))
            {

                totalAllPosts += await _unitOfWork.GetRepository<Advertising>()
                    .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date);

                totalDraftPosts += await _unitOfWork.GetRepository<Advertising>()
                    .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date &&
                                     x.Status == AdvertisingStatus.Draft.GetDescriptionFromEnum());

                totalPendingPosts += await _unitOfWork.GetRepository<Advertising>()
                    .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date &&
                                     x.Status == AdvertisingStatus.Pending.GetDescriptionFromEnum());

                totalApprovedPosts += await _unitOfWork.GetRepository<Advertising>()
                    .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date &&
                                     x.Status == AdvertisingStatus.Approved.GetDescriptionFromEnum());

                totalRejectedPosts += await _unitOfWork.GetRepository<Advertising>()
                    .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date &&
                                     x.Status == AdvertisingStatus.Rejected.GetDescriptionFromEnum());

                totalExpiredPosts += await _unitOfWork.GetRepository<Advertising>()
                    .CountAsync(x => DateOnly.FromDateTime(x.CreateAt.Value) == date &&
                                     x.Status == AdvertisingStatus.Expired.GetDescriptionFromEnum());

            }


            return new AdvertisingReport
            {
                StartDate = startDate,
                EndDate = endDate,
                AllPosts = totalAllPosts,
                DraftPosts = totalDraftPosts,
                PendingPosts = totalPendingPosts,
                ApprovedPosts = totalApprovedPosts,
                RejectedPosts = totalRejectedPosts,
                ExpiredPosts = totalExpiredPosts,
            };
        }


    }
}
