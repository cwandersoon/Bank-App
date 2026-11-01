using BankApp.Data.DTOs;

namespace BankApp.Services
{
    public interface IStatisticsService
    {
        Task<List<CountryStatisticsDto>> GetCountryStatisticsAsync();
        Task<List<TopCustomerDto>> GetTopCustomersAsync(string country);
    }
}
