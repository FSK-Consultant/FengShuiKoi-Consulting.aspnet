using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Payment
{
    public class ConfirmWebhookRequest
    {
        [Required(ErrorMessage = "WebhookUrl is required")]
        public string WebhookUrl { get; set; }
    }
}
