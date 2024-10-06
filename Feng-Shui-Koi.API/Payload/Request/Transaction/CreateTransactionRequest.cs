namespace Feng_Shui_Koi.API.Payload.Request.Transaction
{
    public class CreateTransactionRequest
    {
        public string Status { get; set; }
        public string? Description { get; set; }
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public Guid AdvertisingId { get; set; }
    }
}
