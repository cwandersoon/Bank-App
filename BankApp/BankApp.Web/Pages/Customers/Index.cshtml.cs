using AutoMapper;
using BankApp.Data;
using BankApp.Services;
using BankApp.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BankApp.Web.Pages.Customers
{
    [Authorize(Roles = Roles.Admin + "," + Roles.Cashier)]
    public class IndexModel : PageModel
    {
        public List<CustomerSearchViewModel> Customers { get; set; } = new();
        public string Q { get; set; } = string.Empty;
        public string SortColumn { get; set; } = string.Empty;
        public string SortOrder { get; set; } = string.Empty;
        public int CurrentPage { get; set; }
        public int PageCount { get; set; }

        private readonly IMapper _mapper;
        private readonly ICustomerService _customerService;

        public IndexModel(IMapper mapper, ICustomerService customerService)
        {
            _mapper = mapper;
            _customerService = customerService;
        }
        public async Task OnGetAsync(string? q, string? sortColumn, string? sortOrder, int pageNo = 1)
        {
            if (pageNo < 1) pageNo = 1;

            Q = q ?? string.Empty;
            SortColumn = sortColumn ?? string.Empty;
            SortOrder = sortOrder ?? string.Empty;
            CurrentPage = pageNo;

            var result = await _customerService.SearchCustomersAsync(q, sortColumn, sortOrder, pageNo);
            Customers = _mapper.Map<List<CustomerSearchViewModel>>(result.Results);
            PageCount = result.PageCount;
        }

        public string NextSortOrder(string column)
        {
            return SortColumn == column && SortOrder == "asc" ? "desc" : "asc";
        }
    }
}
