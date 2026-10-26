using BankApp.Data.DTOs;

namespace BankApp.Services
{
    public interface IAccountService
    {
        Task<AccountDetailsDto?> GetAccountDetailsAsync(int accountId);
        Task<List<TransactionDto>> GetTransactionsAsync(int accountId, int skip, int take);
    }
}
