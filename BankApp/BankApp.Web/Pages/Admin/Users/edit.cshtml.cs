using AutoMapper;
using BankApp.Data;
using BankApp.Data.DTOs;
using BankApp.Services;
using BankApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BankApp.Web.Pages.Admin.Users
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public UserEditViewModel Input { get; set; } = new();
        public string UserId { get; set; } = string.Empty;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public EditModel(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            UserId = id;
            Input = _mapper.Map<UserEditViewModel>(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string id)
        {
            UserId = id;

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (id == currentUserId && Input.Role != Roles.Admin)
                ModelState.AddModelError("Input.Role", "You cannot remove your own Admin role.");

            if (!ModelState.IsValid)
                return Page();

            var userFormDto = _mapper.Map<UserFormDto>(Input);
            var result = await _userService.UpdateUserAsync(id, userFormDto);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return Page();
            }

            TempData["SuccessMessage"] = $"User {Input.Email.Trim()} updated.";
            return RedirectToPage("./Index");
        }
    }
}