using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Pond
{
    public class UpdatePondRequest
    {
        [MaxLength(50, ErrorMessage = "Material's max length is 50 characters")]
        public string? Material { get; set; }

        [MaxLength(50, ErrorMessage = "Shape's max length is 50 characters")]
        public string? Shape { get; set; }

        [MaxLength(20, ErrorMessage = "WaterLevel's max length is 20 characters")]
        public string? WaterLevel { get; set; }

        [MaxLength(255, ErrorMessage = "Description's max length is 255 characters")]
        public string? Description { get; set; }

        [MaxLength(500, ErrorMessage = "UrlImg's max length is 500 characters")]
        public string? UrlImg { get; set; }
       
        [Required(ErrorMessage = "ItemTypeId is wrong")]
        public Guid ItemTypeId { get; set; }
    }
}
