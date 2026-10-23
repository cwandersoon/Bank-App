using AutoMapper;
using BankApp.Services;
using BankApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BankApp.Web.Pages
{
    public class IndexModel : PageModel
    {
        public List<CountryStatisticsViewModel> Countries { get; set; } = new();
        private readonly IMapper _mapper;
        private readonly IStatisticsService _statisticsService;

        public IndexModel(IMapper mapper, IStatisticsService statisticsService)
        {
            _mapper = mapper;
            _statisticsService = statisticsService;
        }

        public async Task OnGetAsync()
        {
            var dtos = await _statisticsService.GetCountryStatisticsAsync();
            Countries = _mapper.Map<List<CountryStatisticsViewModel>>(dtos);
        }
    }
}
