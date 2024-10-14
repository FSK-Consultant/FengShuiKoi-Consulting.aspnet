namespace Feng_Shui_Koi.API.Payload.Request.Consulting
{
    public class CreateConsultingRequest
    {
        public string? Description { get; set; }
        public Guid FengShuiId { get; set; }

        List<ConsultingDetailRequest> ConsultingDetails { get; set; }

    }

    public class ConsultingDetailRequest
    {
        public string ItemType { get; set; }
        public Guid ItemId { get; set; }
    }
}
