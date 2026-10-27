using BankApp.Data;
using BankApp.Data.DTOs;
using BankApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.Identity.Client.NativeInterop;
using System.Security.Principal;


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

        public async Task<ErrorCode> DepositAsync(int accountId, decimal amount)
        {
            if (amount <= 0 || amount != Math.Round(amount, 2))
                return ErrorCode.IncorrectAmount;

            var account = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId);
            if (account == null)
                return ErrorCode.AccountNotFound;

            account.Balance += amount;

            _dbContext.Transactions.Add(new Transaction
            {
                AccountId = accountId,
                Date = DateOnly.FromDateTime(DateTime.Now),
                Type = TransactionTypes.Credit,
                Operation = TransactionTypes.CreditInCash,
                Amount = amount,
                Balance = account.Balance
            });

            await _dbContext.SaveChangesAsync();
            return ErrorCode.OK;
        }
        public async Task<ErrorCode> WithdrawAsync(int accountId, decimal amount)
        {
            if (amount <= 0 || amount != Math.Round(amount, 2))
                return ErrorCode.IncorrectAmount;

            var account = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId);
            if (account == null)
                return ErrorCode.AccountNotFound;

            if (account.Balance < amount)
                return ErrorCode.BalanceTooLow;

            account.Balance -= amount;

            _dbContext.Transactions.Add(new Transaction
            {
                AccountId = accountId,
                Date = DateOnly.FromDateTime(DateTime.Now),
                Type = TransactionTypes.Debit,
                Operation = TransactionTypes.WithdrawalInCash,
                Amount = -amount,
                Balance = account.Balance
            });

            await _dbContext.SaveChangesAsync();
            return ErrorCode.OK;
        }

        public async Task<ErrorCode> TransferAsync(int fromAccountId, int toAccountId, decimal amount)
        {
            if (amount <= 0 || amount != Math.Round(amount, 2))
                return ErrorCode.IncorrectAmount;

            if (fromAccountId == toAccountId)
                return ErrorCode.SameAccount;

            var fromAccount = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.AccountId == fromAccountId);
            if (fromAccount == null)
                return ErrorCode.AccountNotFound;

            var toAccount = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.AccountId == toAccountId);
            if (toAccount == null)
                return ErrorCode.AccountNotFound;

            if (fromAccount.Balance < amount)
                return ErrorCode.BalanceTooLow;

            fromAccount.Balance -= amount;
            toAccount.Balance += amount;

            _dbContext.Transactions.Add(new Transaction
            {
                AccountId = fromAccount.AccountId,
                Account = toAccount.AccountId.ToString(),
                Date = DateOnly.FromDateTime(DateTime.Now),
                Type = TransactionTypes.Debit,
                Operation = TransactionTypes.RemittanceToAnotherBank,
                Amount = -amount,
                Balance = fromAccount.Balance
            });

            _dbContext.Transactions.Add(new Transaction
            {
                AccountId = toAccount.AccountId,
                Account = fromAccount.AccountId.ToString(),
                Date = DateOnly.FromDateTime(DateTime.Now),
                Type = TransactionTypes.Credit,
                Operation = TransactionTypes.CollectionFromAnotherBank,
                Amount = amount,
                Balance = toAccount.Balance
            });

            await _dbContext.SaveChangesAsync();
            return ErrorCode.OK;
        }
    }
}
