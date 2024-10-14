using AutoMapper;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.API.Payload.Request.Transaction;
using Feng_Shui_Koi.API.Payload.Response.Transaction;
namespace Feng_Shui_Koi.API.Mappers
{
    public class TransactionMapper : Profile
    {
        public TransactionMapper()
        {
            CreateMap<CreateTransactionRequest, Transaction>();
            CreateMap<Transaction, CreateTransactionResponse>();
            CreateMap<Transaction, GetTransactionResponse>();
        }
    }
}
