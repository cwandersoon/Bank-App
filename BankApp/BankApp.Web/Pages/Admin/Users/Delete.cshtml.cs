using AutoMapper;
using BankApp.Services;
using BankApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BankApp.Web.Pages.Admin.Users
{
    public class DeleteModel : PageModel
    {
        public UserListViewModel? UserToDelete { get; set; }
        public bool IsCurrentUser { get; set; }
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public DeleteModel(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            UserToDelete = _mapper.Map<UserListViewModel>(user);
            IsCurrentUser = id == User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string id)
        {
            if (id == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                TempData["ErrorMessage"] = "You cannot delete your own account.";
                return RedirectToPage("./Index");
            }

            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            var result = await _userService.DeleteUserAsync(id);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                UserToDelete = _mapper.Map<UserListViewModel>(user);
                return Page();
            }

            TempData["SuccessMessage"] = $"User {user.Email} deleted.";
            return RedirectToPage("./Index");
        }
    }
}