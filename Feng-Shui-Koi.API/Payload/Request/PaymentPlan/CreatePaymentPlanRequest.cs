using System.ComponentModel.DataAnnotations;
namespace Feng_Shui_Koi.API.Payload.Request.PaymentPlan
{
    public class CreatePaymentPlanRequest
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(50, ErrorMessage = "Name's max length is 50 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Amount is required")]
        public decimal Amount { get; set; }
        
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
        [Required(ErrorMessage = "ExpiredDay is required")]        
        public int ExpiredDay { get; set; }
    }

}
