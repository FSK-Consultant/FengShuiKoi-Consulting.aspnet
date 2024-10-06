using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.PaymentPlan
{
    public class UpdatePaymentPlanRequest
    {
        [MaxLength(50, ErrorMessage = "Name's max length is 50 characters")]
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public int ExpiredDay { get; set; }
    }
}
