using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.Element
{
    public class ElementRequest
    {
        [Required(ErrorMessage = "BirthDate is required")]
        public DateOnly BirthDate { get; set; }
    }
}
