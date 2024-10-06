using System.ComponentModel.DataAnnotations;
namespace Feng_Shui_Koi.API.Payload.Request.PaymentPlan
{
    public class CreatePaymentPlanRequest
    {
        
        public decimal Amount { get; set; }
        
        public string Status { get; set; }
        
        public string Description { get; set; }
        
        public int ExpiredDay { get; set; }
    }

}
