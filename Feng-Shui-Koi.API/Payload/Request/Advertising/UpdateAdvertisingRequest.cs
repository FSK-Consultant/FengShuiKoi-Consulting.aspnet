using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Advertising
{
    public class UpdateAdvertisingRequest
    {
        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }
    }
}
