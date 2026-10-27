using BankApp.Data.DTOs;

namespace BankApp.Services
{
    public interface IAccountService
    {
        Task<AccountDetailsDto?> GetAccountDetailsAsync(int accountId);
        Task<List<TransactionDto>> GetTransactionsAsync(int accountId, int skip, int take);
        Task<ErrorCode> DepositAsync(int accountId, decimal amount);
        Task<ErrorCode> WithdrawAsync(int accountId, decimal amount);
        Task<ErrorCode> TransferAsync(int fromAccountId, int toAccountId, decimal amount);
    }
}
