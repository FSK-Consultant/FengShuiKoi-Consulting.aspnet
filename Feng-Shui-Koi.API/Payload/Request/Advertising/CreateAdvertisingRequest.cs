using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Advertising
{
    public class CreateAdvertisingRequest
    {
        public string? Title { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        public decimal? Price { get; set; }

        [Required(ErrorMessage = "Image is required")]

        public IFormFile Image { get; set; }

        [Required(ErrorMessage = "UserId is required")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "PaymentPlanId is required")]
        public Guid PaymentPlanId { get; set; }

        [Required(ErrorMessage = "ItemTypeName is required")]
        [MaxLength(20, ErrorMessage = "ItemTypeName max length is 20 characters")]
        public string ItemTypeName { get; set; }
    }
}
