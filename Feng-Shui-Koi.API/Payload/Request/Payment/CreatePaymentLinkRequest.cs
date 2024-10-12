using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Payment
{
    public class CreatePaymentLinkRequest
    {
        [Required(ErrorMessage = "AdvertisingId is required")]
        public Guid AdvertisingId { get; set; }
        [Required(ErrorMessage = "PaymentPlanId is required")]
        public Guid PaymentPlanId { get; set; }
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
        [Required(ErrorMessage = "ReturnUrl is required")]
        public string ReturnUrl { get; set; }
        [Required(ErrorMessage = "CanceUrl is required")]
        public string CanceUrl { get; set; }
    }
}
