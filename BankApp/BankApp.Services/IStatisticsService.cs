using BankApp.Data.DTOs;

namespace BankApp.Services
{
    public interface IStatisticsService
    {
        Task<List<CountryStatisticsDto>> GetCountryStatisticsAsync();
    }
}
