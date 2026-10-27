using AutoMapper;
using BankApp.Data;
using BankApp.Services;
using BankApp.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BankApp.Web.Pages.Customers
{
    [Authorize(Roles = Roles.Admin + "," + Roles.Cashier)]
    public class DetailsModel : PageModel
    {
        public CustomerDetailsViewModel? Customer { get; set; }
        public int? CustomerId { get; set; }
        public bool CustomerNotFound { get; set; }
        private readonly IMapper _mapper;
        private readonly ICustomerService _customerService;
        public DetailsModel(IMapper mapper, ICustomerService customerService)
        {
            _mapper = mapper;
            _customerService = customerService;
        }
        public async Task OnGetAsync(int? id)
        {
            CustomerId = id;

            if (id == null)
                return;

            var customerDto = await _customerService.GetCustomerDetailsAsync((int)id);
            if (customerDto == null)
            {
                CustomerNotFound = true;
                return;
            }

            Customer = _mapper.Map<CustomerDetailsViewModel>(customerDto);
        }
    }
}
