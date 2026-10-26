using BankApp.Data;
using BankApp.Data.DTOs;
using Microsoft.EntityFrameworkCore;


namespace BankApp.Services
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _dbContext;
        public AccountService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<AccountDetailsDto?> GetAccountDetailsAsync(int accountId)
        {
            return await _dbContext.Accounts
                .Where(a => a.AccountId == accountId)
                .Select(a => new AccountDetailsDto
                {
                    AccountId = a.AccountId,
                    Balance = a.Balance,
                    Created = a.Created,
                    Frequency = a.Frequency,
                    TransactionCount = a.Transactions.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<TransactionDto>> GetTransactionsAsync(int accountId, int skip, int take)
        {
            return await _dbContext.Transactions
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.TransactionId)
                .Skip(skip)
                .Take(take)
                .Select(t => new TransactionDto
                {
                    TransactionId = t.TransactionId,
                    Date = t.Date,
                    Type = t.Type,
                    Operation = t.Operation,
                    Amount = t.Amount,
                    Balance = t.Balance,
                    Symbol = t.Symbol,
                    Bank = t.Bank,
                    Account = t.Account
                })
                .ToListAsync();
        }   
    }
}
