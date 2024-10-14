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
using Feng_Shui_Koi.API.Enums;
using Feng_Shui_Koi.API.Utils;



namespace YourProject.API.Services.Implements
{
    public class TransactionService : BaseService<TransactionService>, ITransactionService
    {
        public TransactionService(IUnitOfWork<FskContext> unitOfWork, ILogger<TransactionService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, logger, mapper, httpContextAccessor)
        {
        }

        //private readonly IUnitOfWork<YourDbContext> _unitOfWork;
        //private readonly IMapper _mapper;
        //private readonly ILogger<TransactionService> _logger;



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
            if(advertising== null)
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
    }
}
