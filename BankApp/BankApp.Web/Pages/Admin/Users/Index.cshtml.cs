using AutoMapper;
using BankApp.Services;
using BankApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;


namespace BankApp.Web.Pages.Admin.Users
{
    public class IndexModel : PageModel
    {
        public List<UserListViewModel> Users { get; set; } = new();
        public string? CurrentUserId { get; set; }
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public IndexModel(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        public async Task OnGetAsync()
        {
            CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var userDtos = await _userService.GetAllUsersAsync();
            Users = _mapper.Map<List<UserListViewModel>>(userDtos);
        }
    }
}
