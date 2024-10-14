namespace Feng_Shui_Koi.API.Payload.Response.Transaction
{
    public class DailyTransactionReport
    {
        public DateOnly Date { get; set; } 
        public decimal TotalAmount { get; set; } 
        public int SuccessCount { get; set; } 
        public int CancelCount { get; set; } 
    }
}
