namespace Feng_Shui_Koi.API.Payload.Response.Transaction
{
    public class CreateTransactionResponse
    {
        public Guid Id { get; set; }
        public DateTime CreateAt { get; set; }
        public string Status { get; set; }
        public string? Description { get; set; }
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public Guid AdvertisingId { get; set; }
       

    }
}
