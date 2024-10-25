using Feng_Shui_Koi.Domain.Paginate; // Ensure you have the correct namespace for IPaginate

namespace Feng_Shui_Koi.API.Payload.Response.Transaction
{
    public class TransactionReportByDayResponse 
    {
        public List<DailyTransactionReport> DailyReports { get; set; }
    }
    public class DailyTransactionReport
    {
        public DateOnly Date { get; set; } 
        public decimal TotalAmount { get; set; } 
        public int SuccessCount { get; set; } 
        public int CancelCount { get; set; } 
    }
}
