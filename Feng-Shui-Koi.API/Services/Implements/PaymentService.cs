using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Payload.Request.Advertising;
using Feng_Shui_Koi.API.Payload.Request.Payment;
using Feng_Shui_Koi.API.Payload.Request.Transaction;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Repository.Interfaces;
using Net.payOS;
using Net.payOS.Types;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class PaymentService : BaseService<PaymentService>, IPaymentService
    {
        private readonly PayOS _payOS;
        private readonly ITransactionService _transactionService;
        private readonly IAdvertisingService _advertisingService;
        //private string _checkSumKey;
        public PaymentService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<PaymentService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor, PayOS payOS, ITransactionService transactionService, IAdvertisingService advertisingService) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _payOS = payOS;
            _transactionService = transactionService;
            _advertisingService = advertisingService;
            //_checkSumKey = configuration.GetValue<string>("PAYOS_CHECKSUM_KEY");

        }

        //public string CreateSignature(decimal amount, string cancelUrl, string description, int orderCode, string returnUrl)
        //{
        //    var parameters = new Dictionary<string, string>
        //{
        //    { "amount", amount.ToString() },
        //    { "cancelUrl", cancelUrl },
        //    { "description", description },
        //    { "orderCode", orderCode.ToString() },
        //    { "returnUrl", returnUrl }
        //};

        //    var sortedParams = new SortedDictionary<string, string>(parameters);

        //    var dataToSign = new StringBuilder();
        //    foreach (var kvp in sortedParams)
        //    {
        //        if (dataToSign.Length > 0)
        //        {
        //            dataToSign.Append("&");
        //        }
        //        dataToSign.Append($"{kvp.Key}={kvp.Value}");
        //    }

        //    using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_checkSumKey)))
        //    {
        //        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dataToSign.ToString()));
        //        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        //    }
        //}
        public async Task<string> CreatePaymentLink(CreatePaymentLinkRequest createPaymentLinkRequest)
        {
            try
            {
                var advertising = await _unitOfWork.GetRepository<Advertising>().SingleOrDefaultAsync(predicate: p => p.Id.Equals(createPaymentLinkRequest.AdvertisingId));
                if (advertising == null) throw new BadHttpRequestException(MessageConstant.AdvertisingMessage.AdvertisingNotFound);
                if(advertising.Status != AdvertisingStatus.Draft.GetDescriptionFromEnum() && advertising.Status != AdvertisingStatus.Expired.GetDescriptionFromEnum())
                throw new BadHttpRequestException(MessageConstant.AdvertisingMessage.PaymentAdvertisingStatusInvalid);
                var paymentPlan = await _unitOfWork.GetRepository<PaymentPlan>().SingleOrDefaultAsync(predicate: p => p.Id.Equals(createPaymentLinkRequest.PaymentPlanId));
                if (paymentPlan == null) throw new BadHttpRequestException(MessageConstant.PaymentPlanMessage.PaymentPlanNotFound);

                UpdateAdvertisingRequest updateAdvertisingRequest = new UpdateAdvertisingRequest
                {
                    PaymentPlanId = createPaymentLinkRequest.PaymentPlanId
                };

                await _advertisingService.UpdateAdvertising(createPaymentLinkRequest.AdvertisingId, updateAdvertisingRequest);

                var transactionExist = await _unitOfWork.GetRepository<Domain.Entites.Transaction>().SingleOrDefaultAsync(
                    predicate: p => p.AdvertisingId.Equals(createPaymentLinkRequest.AdvertisingId) 
                    && p.Status.Equals(TransactionStatus.Pending.GetDescriptionFromEnum()));

                if (transactionExist != null)
                {
                    await CanclePaymentLink(int.Parse(transactionExist.Description));
                    await _transactionService.UpdateStatus(transactionExist.Id, TransactionStatus.Cancelled.GetDescriptionFromEnum());
                }

                var totalAmount = Convert.ToInt32(paymentPlan.Amount);

                var items = new List<ItemData>
            {
                new ItemData(createPaymentLinkRequest.AdvertisingId + "_" + paymentPlan.Id, 1, totalAmount)
            };
                var orderCode = int.Parse(DateTimeOffset.UtcNow.AddHours(7).ToString("ffffff"));

                //var signature = CreateSignature(paymentPlan.Amount, createPaymentLinkRequest.CanceUrl, createPaymentLinkRequest.Description, orderCode, createPaymentLinkRequest.ReturnUrl);

                var paymentLinkRequest = new PaymentData(
                    orderCode: orderCode,
                    amount: totalAmount,
                    description: createPaymentLinkRequest.Description,
                    items: items,
                    returnUrl: createPaymentLinkRequest.ReturnUrl,
                    cancelUrl: createPaymentLinkRequest.CanceUrl
                    //expiredAt: (int)(DateTimeOffset.UtcNow.AddHours(7).ToUnixTimeSeconds() + 300)
                //signature: signature
                );
                CreatePaymentResult response = await _payOS.createPaymentLink(paymentLinkRequest);
                if (response != null)
                {
                    var transaction = await _transactionService.CreateTransaction(new CreateTransactionRequest
                    {
                        Description = orderCode.ToString(),
                        AdvertisingId = createPaymentLinkRequest.AdvertisingId,
                        PaymentMethod = PaymentMethod.PayOS.GetDescriptionFromEnum(),
                        Amount = paymentPlan.Amount
                    });
                    if (transaction == null) 
                    {
                        await CanclePaymentLink(orderCode);
                        throw new Exception(MessageConstant.TransactionMessage.CreateTransactionFailed);
                    }
                    return response.checkoutUrl;
                }
                return null;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, MessageConstant.PaymentMessage.CreatePaymentFailed);
                return null;
            }
        }


        
        public async Task<bool> CanclePaymentLink(int orderCode)
        {
            try
            {
                var response = await _payOS.cancelPaymentLink(orderCode);
                if (response != null) return true;
                return false;
            }catch(Exception ex)
            {
                _logger.LogError(ex, MessageConstant.PaymentMessage.CanclePaymentFailed);
                return false;
            }
        }
        

        public async Task<string> ConfirmWebhook(ConfirmWebhookRequest confirmWebhookRequest)
        {
            try
            {
                var response = await _payOS.confirmWebhook(confirmWebhookRequest.WebhookUrl);
                return response;
            }catch(Exception ex)
            {
                _logger.LogError(ex, MessageConstant.PaymentMessage.ConfirmWebhookFailed);
                return null;
            }
        }

        public async Task<bool> HandleWebhook(WebhookType webhookType)
        {
            try
            {
                WebhookData webhookData = _payOS.verifyPaymentWebhookData(webhookType);
                var transaction = await _unitOfWork.GetRepository<Domain.Entites.Transaction>().SingleOrDefaultAsync(
                    predicate: p => p.Description.Equals(webhookData.orderCode.ToString()) 
                && p.Status.Equals(TransactionStatus.Pending.GetDescriptionFromEnum()));

                var advertising = await _unitOfWork.GetRepository<Advertising>().SingleOrDefaultAsync(predicate: p => p.Id.Equals(transaction.AdvertisingId));
                if (webhookData.code == "00")
                {
                    await _transactionService.UpdateStatus(transaction.Id, TransactionStatus.Success.GetDescriptionFromEnum());
                    UpdateAdvertisingRequest updateAdvertisingRequest = new UpdateAdvertisingRequest
                    {
                        Status = advertising.Status.Equals(AdvertisingStatus.Draft.GetDescriptionFromEnum()) ? AdvertisingStatus.Pending.GetDescriptionFromEnum() : AdvertisingStatus.Approved.GetDescriptionFromEnum()
                    };
                    await _advertisingService.UpdateAdvertising(transaction.AdvertisingId, updateAdvertisingRequest);
                }else
                {
                    if(transaction.Status != TransactionStatus.Success.GetDescriptionFromEnum())
                    {
                        await _transactionService.UpdateStatus(transaction.Id, TransactionStatus.Cancelled.GetDescriptionFromEnum());
                    }
                }
                return true;
            }catch(Exception ex)
            {
                _logger.LogError(ex, MessageConstant.PaymentMessage.HanleWebhookFailed);
                return false;
            }




        }
    }
}
