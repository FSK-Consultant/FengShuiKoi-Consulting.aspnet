using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.Transaction;
using Feng_Shui_Koi.API.Payload.Response.Transaction;
using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Repository.Interfaces;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Services;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.EntityFrameworkCore;



namespace YourProject.API.Services.Implements
{
    public class TransactionService : BaseService<Transaction>, ITransactionService
    {
        //private readonly IUnitOfWork<YourDbContext> _unitOfWork;
        //private readonly IMapper _mapper;
        //private readonly ILogger<TransactionService> _logger;

        public TransactionService(IUnitOfWork<FskContext> unitOfWork, ILogger<Transaction> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor)
            : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<CreateTransactionResponse> CreateTransaction(CreateTransactionRequest createTransactionRequest)
        {
            Advertising advertising = await _unitOfWork.GetRepository<Advertising>().SingleOrDefaultAsync(
                predicate: x => x.Id.Equals(createTransactionRequest.AdvertisingId));
            _logger.LogInformation($"Creating new transaction with details: {createTransactionRequest.Description}");
            Transaction newTransaction = _mapper.Map<Transaction>(createTransactionRequest);
            newTransaction.Id = Guid.NewGuid();
            newTransaction.CreateAt = DateTime.UtcNow.AddHours(7);
            newTransaction.Description = createTransactionRequest.Description;
            newTransaction.PaymentMethod = createTransactionRequest.PaymentMethod;
            newTransaction.Amount = createTransactionRequest.Amount;
            if (advertising == null)
                throw new KeyNotFoundException(MessageConstant.TransactionMessage.AdvertisingNotFound);
            else
                newTransaction.AdvertisingId = createTransactionRequest.AdvertisingId;
            await _unitOfWork.GetRepository<Transaction>().InsertAsync(newTransaction);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            if (!isSuccessful) throw new Exception(MessageConstant.TransactionMessage.CreateTransactionFailed);
            return _mapper.Map<CreateTransactionResponse>(newTransaction);
        }

        public async Task<GetTransactionResponse> GetTransactionById(Guid id)
        {
            if (id == Guid.Empty) throw new BadHttpRequestException(MessageConstant.TransactionMessage.EmptyTransactionId);

            // Fetch transaction from the repository
            Transaction transaction = await _unitOfWork.GetRepository<Transaction>().SingleOrDefaultAsync(
                predicate: x => x.Id.Equals(id));

            if (transaction == null) throw new KeyNotFoundException(MessageConstant.TransactionMessage.TransactionNotFound);

            // Map the transaction entity to response
            return _mapper.Map<GetTransactionResponse>(transaction);
        }

        public async Task<IPaginate<GetTransactionResponse>> GetTransactions(int page, int size)
        {
            IPaginate<GetTransactionResponse> transactions = await _unitOfWork.GetRepository<Transaction>().GetPagingListAsync(
                selector: x => new GetTransactionResponse
                {
                    Id = x.Id,
                    CreateAt = x.CreateAt,
                    Status = x.Status,
                    Description = x.Description,
                    PaymentMethod = x.PaymentMethod,
                    Amount = x.Amount,
                    AdvertisingId = x.AdvertisingId
                },
                page: page,
                size: size
                );
            return transactions;
        }

        public async Task<TransactionReportResponse> GetTransactionReportByDateRange(DateOnly startDate, DateOnly endDate, int page, int size)
        {
            
            IPaginate<GetTransactionResponse> transactions = await _unitOfWork.GetRepository<Transaction>().GetPagingListAsync(
                selector: t => new GetTransactionResponse
                {
                    CreateAt = t.CreateAt, 
                    Amount = t.Amount,
                    Status = t.Status 
                },
                predicate: t => DateOnly.FromDateTime(t.CreateAt) >= startDate && DateOnly.FromDateTime(t.CreateAt) <= endDate && t.Status != "Pending",
                orderBy: o => o.OrderBy(t => t.CreateAt),
                page: page,
                size: size
            );

            // Group by DateOnly and calculate the totals for each day
            var dailyReports = transactions.Items
    .GroupBy(t => DateOnly.FromDateTime(t.CreateAt)) // Convert DateTime to DateOnly
    .Select(g => new DailyTransactionReport
    {
        Date = g.Key,
        TotalAmount = g.Where(t => t.Status == "Success").Sum(t => t.Amount), 
        SuccessCount = g.Count(t => t.Status == "Success"), 
        CancelCount = g.Count(t => t.Status == "Cancel") 
    })
    .OrderBy(r => r.Date) // Sort by date
    .ToList();

            // Return the report with daily summaries
            return new TransactionReportResponse
            {
                DailyReports = dailyReports // Set the daily report list
            };
        }





    }
}
