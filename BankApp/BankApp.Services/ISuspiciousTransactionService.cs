using BankApp.Data.DTOs;

namespace BankApp.Services
{
    public interface ISuspiciousTransactionService
    {
        Task<int> GetLatestTransactionIdAsync();
        Task<List<SuspiciousTransactionDto>> GetSuspiciousTransactionsAsync(string country, int afterTransactionId, int upToTransactionId);
    }
}
