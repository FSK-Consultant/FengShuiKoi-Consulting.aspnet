using Feng_Shui_Koi.Domain.Paginate; // Ensure you have the correct namespace for IPaginate

namespace Feng_Shui_Koi.API.Payload.Response.Transaction
{
    public class TransactionReportByWeekResponse
    {
      
        public List<WeeklyTransactionReport> WeeklyReports { get; set; }
    }
}
