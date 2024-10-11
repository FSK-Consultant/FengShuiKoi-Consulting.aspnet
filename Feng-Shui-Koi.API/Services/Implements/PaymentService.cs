using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.Payment;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Repository.Interfaces;
using Net.payOS;
using Net.payOS.Types;
using System.Security.Cryptography;
using System.Text;

namespace Feng_Shui_Koi.API.Services.Implements
{
    public class PaymentService : BaseService<PaymentService>, IPaymentService
    {
        private readonly PayOS _payOS;
        //private string _checkSumKey;
        public PaymentService(IUnitOfWork<FskContext> unitOfWork, ILogger<PaymentService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor,IConfiguration configuration, PayOS payOS) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _payOS = payOS;
            //_checkSumKey = configuration.GetValue<string>("PAYOS_CHECKSUM_KEY");

        }

        //public string CreateSignature(decimal amount, string cancelUrl, string description, long orderCode, string returnUrl)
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
        public async Task<string> CheckOut(CreatePaymentLinkRequest createPaymentLinkRequest)
        {
            var user = await _unitOfWork.GetRepository<User>().SingleOrDefaultAsync(predicate: p => p.Id.Equals(createPaymentLinkRequest.UserId));
            if (user == null) throw new BadHttpRequestException(MessageConstant.UserMessage.UserNotFound);
            var paymentPlan = await _unitOfWork.GetRepository<PaymentPlan>().SingleOrDefaultAsync(predicate: p => p.Id.Equals(createPaymentLinkRequest.PaymentPlanId));
            if (paymentPlan == null) throw new BadHttpRequestException(MessageConstant.PaymentPlanMessage.PaymentPlanNotFound);
            var totalAmount = Convert.ToInt32(paymentPlan.Amount);
            var items = new List<ItemData>
            {
                new ItemData(createPaymentLinkRequest.UserId + "_" + paymentPlan.Id, 1, totalAmount)
            };
            var orderCode = long.Parse(DateTimeOffset.UtcNow.AddDays(7).ToString("ffffff"));

            //var signature = CreateSignature(paymentPlan.Amount, createPaymentLinkRequest.CanceUrl, createPaymentLinkRequest.Description, orderCode, createPaymentLinkRequest.ReturnUrl);

            var paymentLinkRequest = new PaymentData(
                orderCode: orderCode,
                amount: totalAmount,
                description: createPaymentLinkRequest.Description,
                items: items,
                returnUrl: createPaymentLinkRequest.ReturnUrl,
                cancelUrl: createPaymentLinkRequest.CanceUrl
                //signature: signature
            );
            var response = await _payOS.createPaymentLink(paymentLinkRequest);
            if (response == null) throw new Exception(MessageConstant.PaymentMessage.CreatePaymentFailed);
            return response.checkoutUrl;
        }
    }
}
