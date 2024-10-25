using Feng_Shui_Koi.Domain.Paginate; // Ensure you have the correct namespace for IPaginate

namespace Feng_Shui_Koi.API.Payload.Response.Transaction
{
    public class TransactionReportByWeekResponse
    {
      
        public List<WeeklyTransactionReport> WeeklyReports { get; set; }
    }
    public class WeeklyTransactionReport
    {
        public int WeekNumberInMonth { get; set; }       
        public int MonthNumber { get; set; }    
        public decimal TotalAmount { get; set; }         
        public int SuccessCount { get; set; }            
        public int CancelCount { get; set; }           
                
    }
}
