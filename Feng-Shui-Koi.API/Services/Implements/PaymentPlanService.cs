using AutoMapper;
using Feng_Shui_Koi.API.Services;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Domain.Paginate;
using Feng_Shui_Koi.Repository.Interfaces;
using Feng_Shui_Koi.API.Payload.Request.PaymentPlan;
using Feng_Shui_Koi.API.Payload.Response.PaymentPlan;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Constants;
using Microsoft.EntityFrameworkCore;

public class PaymentPlanService : BaseService<PaymentPlan>, IPaymentPlanService
{
    public PaymentPlanService(IUnitOfWork<FskContext> unitOfWork, ILogger<PaymentPlan> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        : base(unitOfWork, logger, mapper, httpContextAccessor)
    {
    }


    public async Task<CreatePaymentPlanResponse> CreatePaymentPlan(CreatePaymentPlanRequest createPaymentPlanRequest)
    {
        _logger.LogInformation("Creating new PaymentPlan...");
        PaymentPlan newPaymentPlan = _mapper.Map<PaymentPlan>(createPaymentPlanRequest);
        newPaymentPlan.Id = Guid.NewGuid();
        newPaymentPlan.CreateAt = DateTime.UtcNow.AddHours(7);
        newPaymentPlan.UpdateAt = DateTime.UtcNow.AddHours(7);
        await _unitOfWork.GetRepository<PaymentPlan>().InsertAsync(newPaymentPlan);
        bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
        if (!isSuccessful) throw new Exception(MessageConstant.PaymentPlanMessage.CreatePaymentPlanFailed);

        return _mapper.Map<CreatePaymentPlanResponse>(newPaymentPlan);
    }


    public async Task<CreatePaymentPlanResponse> GetPaymentPlanById(Guid id)
    {
        if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.PaymentPlanMessage.EmptyPaymentPlanId);

        PaymentPlan paymentPlan = await _unitOfWork.GetRepository<PaymentPlan>().SingleOrDefaultAsync(
            predicate: x => x.Id.Equals(id));

        if (paymentPlan == null) throw new KeyNotFoundException(MessageConstant.PaymentPlanMessage.PaymentPlanNotFound);

        return _mapper.Map<CreatePaymentPlanResponse>(paymentPlan);
    }
    public async Task<IPaginate<GetPaymentPlanResponse>> GetPaymentPlans(int page, int size)
    {
        IPaginate<GetPaymentPlanResponse> paymentPlans = await _unitOfWork.GetRepository<PaymentPlan>().GetPagingListAsync(

            selector: x => new GetPaymentPlanResponse
            {
                Id = x.Id,
                Amount = x.Amount,
                Status = x.Status,
                Description = x.Description,
                CreateAt = (DateTime)x.CreateAt,
                ExpiredDay = x.ExpiredDay
            },
            page: page,
            size: size
        );

        return (IPaginate<GetPaymentPlanResponse>)paymentPlans;
    }


    public async Task<bool> UpdatePaymentPlan(Guid id, UpdatePaymentPlanRequest updatePaymentPlanRequest)
    {
        if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.PaymentPlanMessage.EmptyPaymentPlanId);

        PaymentPlan existingPaymentPlan = await _unitOfWork.GetRepository<PaymentPlan>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
        if (existingPaymentPlan == null) throw new KeyNotFoundException(MessageConstant.PaymentPlanMessage.PaymentPlanNotFound);

        existingPaymentPlan = _mapper.Map(updatePaymentPlanRequest, existingPaymentPlan);
        existingPaymentPlan.UpdateAt = DateTime.UtcNow.AddHours(7);

        _unitOfWork.GetRepository<PaymentPlan>().UpdateAsync(existingPaymentPlan);
        return await _unitOfWork.CommitAsync() > 0;
    }

}


