using BankApp.Data.DTOs;
using BankApp.Data;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services
{
    public class SuspiciousTransactionService : ISuspiciousTransactionService
    {
        public const decimal SingleTransactionLimit = 15000m;
        public const decimal TotalLimit = 23000m;
        public const int WindowHours = 72;
        private readonly ApplicationDbContext _dbContext;

        public SuspiciousTransactionService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> GetLatestTransactionIdAsync()
        {
            return await _dbContext.Transactions.MaxAsync(t => (int?)t.TransactionId) ?? 0;
        }

        public async Task<List<SuspiciousTransactionDto>> GetSuspiciousTransactionsAsync(string country, int afterTransactionId, int upToTransactionId)
        {
            var suspiciousDict = new Dictionary<int, SuspiciousTransactionDto>();

            var transactionsOverLimit = await TransactionsInCountry(country)
                .Where(t => t.TransactionId > afterTransactionId && t.TransactionId <= upToTransactionId)
                .Where(t => Math.Abs(t.Amount) > SingleTransactionLimit)
                .ToListAsync();

            foreach (var transaction in transactionsOverLimit)
            {
                transaction.Reason = $"Single transaction exceeds {SingleTransactionLimit:N0}";
                suspiciousDict[transaction.TransactionId] = transaction;
            }

            var transactionTimeLimit = DateOnly.FromDateTime(DateTime.Now.AddHours(-WindowHours));

            var transactionsInTimeWindow = await TransactionsInCountry(country)
                .Where(t => t.Date >= transactionTimeLimit && t.TransactionId <= upToTransactionId)
                .ToListAsync();

            foreach (var customer in transactionsInTimeWindow.GroupBy(t => t.CustomerId))
            {
                var totalAmount = customer.Sum(t => Math.Abs(t.Amount));
                if (totalAmount <= TotalLimit)
                    continue;

                var reason = $"Total last {WindowHours} h: {totalAmount:N2}";

                foreach (var t in customer.Where(t => t.TransactionId > afterTransactionId))
                {
                    if (suspiciousDict.TryGetValue(t.TransactionId, out var existing))
                    {
                        existing.Reason += "; " + reason;
                    }
                    else
                    {
                        t.Reason = reason;
                        suspiciousDict[t.TransactionId] = t;
                    }
                }
            }

            return suspiciousDict.Values
                .OrderBy(t => t.CustomerId)
                .ThenBy(t => t.AccountId)
                .ThenBy(t => t.TransactionId)
                .ToList();
        }

        private IQueryable<SuspiciousTransactionDto> TransactionsInCountry(string country)
        {
            return _dbContext.Dispositions
                .Where(d => d.Type == DispositionTypes.Owner && d.Customer.Country == country)
                .SelectMany(d => d.Account.Transactions.Select(t => new SuspiciousTransactionDto
                {
                    CustomerId = d.CustomerId,
                    CustomerName = d.Customer.Givenname + " " + d.Customer.Surname,
                    AccountId = t.AccountId,
                    TransactionId = t.TransactionId,
                    Date = t.Date,
                    Amount = t.Amount
                }));
        }

    }
}
