using AutoMapper;
using BankApp.Data.DTOs;
using BankApp.Services;
using BankApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BankApp.Web.Pages.Admin.Users
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public UserCreateViewModel Input { get; set; } = new();
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public CreateModel(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        public void OnGetAsync()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var userFormDto = _mapper.Map<UserFormDto>(Input);
            var result = await _userService.CreateUserAsync(userFormDto);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return Page();
            }

            TempData["SuccessMessage"] = $"User {Input.Email} created.";           
            return RedirectToPage("./Index");
        }
    }
}
