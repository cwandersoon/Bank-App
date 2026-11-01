using AutoMapper;
using BankApp.Data;
using BankApp.Services;
using BankApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BankApp.Web.Pages.Countries
{
    [ResponseCache(Duration = 60, VaryByQueryKeys = ["country"], VaryByHeader = "Cookie")]
    public class DetailsModel : PageModel
    {
        public string CountryName { get; set; } = string.Empty;
        public CountryStatisticsViewModel? Statistics { get; set; }
        public List<TopCustomerViewModel> TopCustomers { get; set; } = new();
        public DateTime GeneratedAt { get; set; }
        private readonly IStatisticsService _statisticsService;
        private readonly IMapper _mapper;

        public DetailsModel(IStatisticsService statisticsService, IMapper mapper)
        {
            _statisticsService = statisticsService;
            _mapper = mapper;
        }
        public async Task<IActionResult> OnGetAsync(string? country)
        {
            var countryInfo = CountryInfo.GetCountryByName(country);
            if (countryInfo == null)
                return NotFound();

            CountryName = countryInfo.Name;

            var allStatistics = await _statisticsService.GetCountryStatisticsAsync();
            var statistics = allStatistics.FirstOrDefault(s => s.Country == countryInfo.Name);
            if (statistics != null)
                Statistics = _mapper.Map<CountryStatisticsViewModel>(statistics);

            var topCustomers = await _statisticsService.GetTopCustomersAsync(countryInfo.Name);
            TopCustomers = _mapper.Map<List<TopCustomerViewModel>>(topCustomers);

            GeneratedAt = DateTime.UtcNow;
            return Page();
        }
    }
}
