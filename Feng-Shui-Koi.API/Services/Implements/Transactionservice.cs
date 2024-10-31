using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Payload.Request.Transaction;
using Feng_Shui_Koi.API.Payload.Response.Transaction;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Repository.Interfaces;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Services;
using Feng_Shui_Koi.Domain.Paginate;
using Microsoft.EntityFrameworkCore;
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Utils;
using Feng_Shui_Koi.Repository.Implements;
using System.Globalization;

namespace YourProject.API.Services.Implements
{
    public class TransactionService : BaseService<TransactionService>, ITransactionService
    {
        public TransactionService(IUnitOfWork<PhongthuyContext> unitOfWork, ILogger<TransactionService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
        }

        public async Task<CreateTransactionResponse> CreateTransaction(CreateTransactionRequest createTransactionRequest)
        {
            Advertising advertising = await _unitOfWork.GetRepository<Advertising>().SingleOrDefaultAsync(
                predicate: x => x.Id.Equals(createTransactionRequest.AdvertisingId));
            _logger.LogInformation($"Creating new transaction with details: {createTransactionRequest.Description}");
            Transaction newTransaction = _mapper.Map<Transaction>(createTransactionRequest);
            newTransaction.Id = Guid.NewGuid();
            newTransaction.CreateAt = DateTime.UtcNow.AddHours(7);
            newTransaction.Status = TransactionStatus.Pending.GetDescriptionFromEnum();
            newTransaction.Description = createTransactionRequest.Description;
            newTransaction.PaymentMethod = createTransactionRequest.PaymentMethod;
            newTransaction.Amount = createTransactionRequest.Amount;
            if (advertising == null)
                throw new KeyNotFoundException(MessageConstant.TransactionMessage.AdvertisingNotFound);
            else
                newTransaction.AdvertisingId = createTransactionRequest.AdvertisingId;
            await _unitOfWork.GetRepository<Transaction>().InsertAsync(newTransaction);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            CreateTransactionResponse createTransactionResponse = null;
            if (isSuccessful)
            {
                createTransactionResponse = _mapper.Map<CreateTransactionResponse>(newTransaction);
            }
            return createTransactionResponse;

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

        public async Task<bool> UpdateStatus(Guid id, string status)
        {
            var transaction = await _unitOfWork.GetRepository<Transaction>().SingleOrDefaultAsync(predicate: x => x.Id.Equals(id));
            if (transaction == null) throw new KeyNotFoundException(MessageConstant.TransactionMessage.TransactionNotFound);
            transaction.Status = status;
            _unitOfWork.GetRepository<Transaction>().UpdateAsync(transaction);
            bool isSuccessful = await _unitOfWork.CommitAsync() > 0;
            return isSuccessful;
        }
        public async Task<TransactionReportByDayResponse> GetTransactionReportByDateRange(DateOnly startDate, DateOnly endDate)
        {
            if (endDate.ToDateTime(TimeOnly.MinValue) - startDate.ToDateTime(TimeOnly.MinValue) > TimeSpan.FromDays(30))
            {
                throw new BadHttpRequestException(MessageConstant.TransactionMessage.DateTimeRangeExceeded);
            }
            if (endDate > DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)))
            {
                throw new BadHttpRequestException(MessageConstant.TransactionMessage.EndDateExceeded);
            }
            if (startDate > endDate)
            {
                throw new BadHttpRequestException(MessageConstant.TransactionMessage.EndDateExceededStartDate);
            }
            var transactions = await _unitOfWork.GetRepository<Transaction>().GetListAsync(
        predicate: t => DateOnly.FromDateTime(t.CreateAt) >= startDate
                        && DateOnly.FromDateTime(t.CreateAt) <= endDate
                        && t.Status != "Pending",
        orderBy: o => o.OrderBy(t => t.CreateAt)
    );
            var allDates = Enumerable.Range(0, (endDate.DayNumber - startDate.DayNumber) + 1)
                             .Select(offset => startDate.AddDays(offset))
                             .ToList();
            var groupedTransactions = transactions
        .GroupBy(t => DateOnly.FromDateTime(t.CreateAt))
        .ToDictionary(g => g.Key, g => new DailyTransactionReport
        {
            Date = g.Key,
            TotalAmount = g.Where(t => t.Status == "Success").Sum(t => t.Amount),
            SuccessCount = g.Count(t => t.Status == "Success"),
            CancelCount = g.Count(t => t.Status == "Cancelled")
        });
            var dailyReports = allDates
        .Select(date => groupedTransactions.ContainsKey(date)
            ? groupedTransactions[date]
            : new DailyTransactionReport
            {
                Date = date,
                TotalAmount = 0,
                SuccessCount = 0,
                CancelCount = 0
            })
        .OrderBy(r => r.Date)
        .ToList();
            return new TransactionReportByDayResponse
            {
                DailyReports = dailyReports
            };
        }
        public async Task<TransactionReportByWeekResponse> GetTransactionReportByWeeks()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
            var currentWeekStart = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
            var startDate = currentWeekStart.AddDays(-5 * 7);
            var transactions = await _unitOfWork.GetRepository<Transaction>().GetListAsync(
                predicate: t => DateOnly.FromDateTime(t.CreateAt) >= startDate
                                && DateOnly.FromDateTime(t.CreateAt) <= today
                                && t.Status != "Pending",
                orderBy: o => o.OrderBy(t => t.CreateAt)
            );

            var weeklyRanges = Enumerable.Range(0, 6)
                                 .Select(offset => currentWeekStart.AddDays(offset * -7))
                                 .Reverse()
                                 .ToList();
            var groupedTransactions = transactions
    .GroupBy(t => GetStartOfWeek(DateOnly.FromDateTime(t.CreateAt)))
    .ToDictionary(g => g.Key, g =>
    {
        var (weekNumberInMonth, adjustedMonth) = GetWeekNumberInMonth(g.Key);

        return new WeeklyTransactionReport
        {
            TotalAmount = g.Where(t => t.Status == "Success").Sum(t => t.Amount),
            SuccessCount = g.Count(t => t.Status == "Success"),
            CancelCount = g.Count(t => t.Status == "Cancelled"),
            WeekNumberInMonth = weekNumberInMonth,
            MonthNumber = adjustedMonth
        };
    });
            var weeklyReports = weeklyRanges
                .Select(weekStartDate =>
                {
                    if (groupedTransactions.ContainsKey(weekStartDate))
                    {
                        return groupedTransactions[weekStartDate];
                    }
                    else
                    {
                        var (weekNumberInMonth, adjustedMonth) = GetWeekNumberInMonth(weekStartDate);
                        return new WeeklyTransactionReport
                        {
                            TotalAmount = 0,
                            SuccessCount = 0,
                            CancelCount = 0,
                            WeekNumberInMonth = weekNumberInMonth,
                            MonthNumber = adjustedMonth
                        };
                    }
                })
                .OrderBy(r => r.MonthNumber)
                .ToList();
            return new TransactionReportByWeekResponse
            {
                WeeklyReports = weeklyReports
            };
        }
        private (int WeekNumber, int MonthNumber) GetWeekNumberInMonth(DateOnly date)
        {
            var firstDayOfMonth = new DateOnly(date.Year, date.Month, 1);
            var firstDayOfWeek = firstDayOfMonth.AddDays(-(int)firstDayOfMonth.DayOfWeek + (int)DayOfWeek.Monday);
            var weekNumber = (date.DayNumber - firstDayOfWeek.DayNumber) / 7 + 1;


            int adjustedMonth = date.Month;
            if (weekNumber == 5)
            {
                adjustedMonth = date.Month == 12 ? 1 : date.Month + 1;
                weekNumber = 1;
            }

            return (weekNumber, adjustedMonth);
        }

        private DateOnly GetStartOfWeek(DateOnly date)
        {
            return date.AddDays(-(int)date.DayOfWeek + (int)DayOfWeek.Monday);
        }

    }
}
