using AutoMapper;
using Feng_Shui_Koi.API.Services;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;
using Feng_Shui_Koi.API.Payload.Request.PaymentPlan;
using Feng_Shui_Koi.API.Payload.Response.PaymentPlan;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Constants;
using Microsoft.EntityFrameworkCore;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Utils;

public class PaymentPlanService : BaseService<PaymentPlan>, IPaymentPlanService
{
    public PaymentPlanService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<PaymentPlan> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        : base(unitOfWork, logger, mapper, httpContextAccessor)
    {
    }


    public async Task<PaymentPlanResponse> CreatePaymentPlan(CreatePaymentPlanRequest createPaymentPlanRequest)
    {
        _logger.LogInformation("Creating new PaymentPlan...");
        PaymentPlan newPaymentPlan = _mapper.Map<PaymentPlan>(createPaymentPlanRequest);
        newPaymentPlan.Id = Guid.NewGuid();
        newPaymentPlan.CreateAt = DateTime.UtcNow.AddHours(7);
        newPaymentPlan.UpdateAt = DateTime.UtcNow.AddHours(7);
        newPaymentPlan.Status = PaymentPlanStatus.Active.GetDescriptionFromEnum();
        await _unitOfWork.GetRepository<PaymentPlan>().InsertAsync(newPaymentPlan);
        bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
        if (!isSuccessful) throw new Exception(MessageConstant.PaymentPlanMessage.CreatePaymentPlanFailed);

        return _mapper.Map<PaymentPlanResponse>(newPaymentPlan);
    }


    public async Task<PaymentPlanResponse> GetPaymentPlanById(Guid id)
    {
        if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.PaymentPlanMessage.EmptyPaymentPlanId);

        PaymentPlan paymentPlan = await _unitOfWork.GetRepository<PaymentPlan>().SingleOrDefaultAsync(
            predicate: x => x.Id.Equals(id));

        if (paymentPlan == null) throw new KeyNotFoundException(MessageConstant.PaymentPlanMessage.PaymentPlanNotFound);

        return _mapper.Map<PaymentPlanResponse>(paymentPlan);
    }
    public async Task<IPaginate<PaymentPlanResponse>> GetPaymentPlans(int page, int size)
    {
        IPaginate<PaymentPlanResponse> paymentPlans = await _unitOfWork.GetRepository<PaymentPlan>().GetPagingListAsync(

            selector: x => new PaymentPlanResponse
            {
                Id = x.Id,
                Amount = x.Amount,
                Name = x.Name,
                Status = x.Status,
                Description = x.Description,
                CreateAt = x.CreateAt,
                ExpiredDay = x.ExpiredDay
            },
            page: page,
            size: size
        );

        return paymentPlans;
    }


    public async Task<bool> UpdatePaymentPlan(Guid id, UpdatePaymentPlanRequest updatePaymentPlanRequest)
    {
        if (id == Guid.Empty)
            throw new BadHttpRequestException(MessageConstant.PaymentPlanMessage.EmptyPaymentPlanId);

        PaymentPlan paymentPlan = await _unitOfWork.GetRepository<PaymentPlan>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));

        if (paymentPlan == null)
            throw new KeyNotFoundException(MessageConstant.PaymentPlanMessage.PaymentPlanNotFound);


        paymentPlan.Name = string.IsNullOrEmpty(updatePaymentPlanRequest.Name) ? paymentPlan.Name : updatePaymentPlanRequest.Name;
        paymentPlan.Amount = updatePaymentPlanRequest.Amount == 0 ? paymentPlan.Amount : updatePaymentPlanRequest.Amount;
        paymentPlan.Status = string.IsNullOrEmpty(updatePaymentPlanRequest.Status) ? paymentPlan.Status : updatePaymentPlanRequest.Status;
        paymentPlan.Description = string.IsNullOrEmpty(updatePaymentPlanRequest.Description) ? paymentPlan.Description : updatePaymentPlanRequest.Description;
        paymentPlan.ExpiredDay = updatePaymentPlanRequest.ExpiredDay == 0 ? paymentPlan.ExpiredDay : updatePaymentPlanRequest.ExpiredDay;

        _unitOfWork.GetRepository<PaymentPlan>().UpdateAsync(paymentPlan);

        bool isSuccessful = await _unitOfWork.CommitAsync() > 0;

        return isSuccessful;
    }

}


