using System.ComponentModel.DataAnnotations;

namespace Feng_Shui_Koi.API.Payload.Request.FengShui
{
    public class GetFengShuiRequest
    {
        //[Required(ErrorMessage = "Element is required")]
        //public string Element { get; set; }

        [Required(ErrorMessage = "Id is required")]
        public string Id { get; set; }
    }
}
