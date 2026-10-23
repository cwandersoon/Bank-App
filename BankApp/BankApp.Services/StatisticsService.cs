using BankApp.Data;
using BankApp.Data.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly ApplicationDbContext _dbContext;
        public StatisticsService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<CountryStatisticsDto>> GetCountryStatisticsAsync()
        {
            return await _dbContext.Dispositions
                .Where(d => d.Type == DispositionTypes.Owner)
                .GroupBy(d => d.Customer.Country)
                .Select(g => new CountryStatisticsDto
                {
                    Country = g.Key,
                    NumberOfCustomers = g.Select(d => d.CustomerId).Distinct().Count(),
                    NumberOfAccounts = g.Count(),
                    TotalBalance = g.Sum(d => d.Account.Balance)
                })
                .OrderBy(dto => dto.Country)
                .ToListAsync();
        }
    }
}
