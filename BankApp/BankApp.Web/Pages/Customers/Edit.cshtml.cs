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
    public class EditModel : PageModel
    {
        [BindProperty]
        public CustomerFormViewModel Input { get; set; } = new CustomerFormViewModel();
        public int? CustomerId { get; set; }
        private readonly ICustomerService _customerService;
        private readonly IMapper _mapper;
        public EditModel(ICustomerService customerService, IMapper mapper)
        {
            _customerService = customerService;
            _mapper = mapper;
        }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            CustomerId = id;

            var customerDetails = await _customerService.GetCustomerForEditAsync(id);
            if (customerDetails == null)
                return NotFound();

            Input = _mapper.Map<CustomerFormViewModel>(customerDetails);
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int id)
        {
            CustomerId = id;

            if (!string.IsNullOrWhiteSpace(Input.NationalId) &&
                await _customerService.NationalIdExistsAsync(Input.NationalId, id))
                    {
                        ModelState.AddModelError("Input.NationalId", "A customer with this national ID already exists.");
                    }

            if (!ModelState.IsValid)
                return Page();

            var customerFormDto = _mapper.Map<CustomerFormDto>(Input);
            bool updatedCustomer = await _customerService.UpdateCustomerAsync(id, customerFormDto);

            if (!updatedCustomer)
                return NotFound();

            TempData["SuccessMessage"] = $"Customer {Input.Givenname.Trim()} {Input.Surname.Trim()} has been updated successfully";
            return RedirectToPage("/Customers/Details", new { id });
        }
    }
}
