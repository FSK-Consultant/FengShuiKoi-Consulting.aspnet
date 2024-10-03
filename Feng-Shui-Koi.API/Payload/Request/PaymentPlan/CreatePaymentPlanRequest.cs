using System.ComponentModel.DataAnnotations;
namespace Feng_Shui_Koi.API.Payload.Request.PaymentPlan
{
    public class CreatePaymentPlanRequest
    {
        [Required(ErrorMessage = "Amount is required")]
        [MaxLength(50, ErrorMessage = "Amount's max length is 50 characters")]
        public int Amount { get; set; }
        [Required(ErrorMessage = "Material is required")]
        [MaxLength(50, ErrorMessage = "Material's max length is 50 characters")]
        public string Status { get; set; }
        [Required(ErrorMessage = "Material is required")]
        [MaxLength(50, ErrorMessage = "Material's max length is 50 characters")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Material is required")]
        [MaxLength(50, ErrorMessage = "Material's max length is 50 characters")]
        public int ExpiredDay { get; set; }
    }

}
