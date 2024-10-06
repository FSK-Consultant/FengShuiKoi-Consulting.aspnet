
namespace Feng_Shui_Koi.API.Payload.Response.PaymentPlan
{
    public class PaymentPlanResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public DateTime? CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
        public int ExpiredDay { get; set; }
    }
}
