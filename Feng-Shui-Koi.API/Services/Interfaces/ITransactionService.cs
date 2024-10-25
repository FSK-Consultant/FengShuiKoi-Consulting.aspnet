using Feng_Shui_Koi.API.Payload.Response.Transaction;
using Feng_Shui_Koi.API.Payload.Request.Transaction;
using Feng_Shui_Koi.Domain.Paginate;

namespace Feng_Shui_Koi.API.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<CreateTransactionResponse> CreateTransaction(CreateTransactionRequest createTransactionRequest);
        Task<GetTransactionResponse> GetTransactionById(Guid id);
        Task<IPaginate<GetTransactionResponse>> GetTransactions(int page, int size);
        Task<TransactionReportByDayResponse> GetTransactionReportByDateRange(DateOnly startDate, DateOnly endDate);
        Task<TransactionReportByWeekResponse> GetTransactionReportByWeeks();
        Task<bool> UpdateStatus(Guid id, string status);
    }
}
