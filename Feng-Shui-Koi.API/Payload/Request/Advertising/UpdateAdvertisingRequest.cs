using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Advertising
{
    public class UpdateAdvertisingRequest
    {
        public Guid? PaymentPlanId { get; set; }
        public string? Status { get; set; }
    }
}
