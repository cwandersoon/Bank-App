using AutoMapper;
using BankApp.Data;
using BankApp.Data.DTOs;
using BankApp.Services;
using BankApp.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BankApp.Web.Pages.Customers
{
    [Authorize(Roles = Roles.Admin + "," + Roles.Cashier)]
    public class CreateModel : PageModel
    {
        [BindProperty]
        public CustomerFormViewModel Input { get; set; } = new CustomerFormViewModel();
        private readonly ICustomerService _customerService;
        private readonly IMapper _mapper;
        public CreateModel(ICustomerService customerService, IMapper mapper)
        {
            _customerService = customerService;
            _mapper = mapper;
        }
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (Input.Birthday > DateOnly.FromDateTime(DateTime.Today))
                ModelState.AddModelError("Input.Birthday", "Date of birth cannot be in the future.");

            if (!ModelState.IsValid)
                return Page();

            var customerFormDto = _mapper.Map<CustomerFormDto>(Input);
            var customerId = await _customerService.CreateCustomerAsync(customerFormDto);

            TempData["SuccessMessage"] = $"Customer {Input.Givenname} {Input.Surname} has been created successfully with Id {customerId}.";
            return RedirectToPage("/Customers/Details", new { id = customerId });
        }
    }
}
