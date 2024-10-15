using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Consulting
{
    public class CreateConsultingRequest
    {
        [Required(ErrorMessage = "Description required")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "FengShuiId required")]

        public Guid FengShuiId { get; set; }

        [Required(ErrorMessage = "ItemIds required")]
        public List<Guid> ItemIds { get; set; }
    }
}
