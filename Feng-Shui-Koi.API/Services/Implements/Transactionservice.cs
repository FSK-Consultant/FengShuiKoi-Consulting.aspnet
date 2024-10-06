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



namespace YourProject.API.Services.Implements
{
    public class TransactionService : BaseService<Transaction>, ITransactionService
    {
        //private readonly IUnitOfWork<YourDbContext> _unitOfWork;
        //private readonly IMapper _mapper;
        //private readonly ILogger<TransactionService> _logger;

        public TransactionService(IUnitOfWork<FskContext> unitOfWork,ILogger<Transaction> logger,IMapper mapper, IHttpContextAccessor httpContextAccessor) 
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
            if(createTransactionRequest.AdvertisingId == advertising.Id)
            newTransaction.AdvertisingId = createTransactionRequest.AdvertisingId;
            else
                throw new KeyNotFoundException(MessageConstant.TransactionMessage.AdvertisingNotFound);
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


    }
}
