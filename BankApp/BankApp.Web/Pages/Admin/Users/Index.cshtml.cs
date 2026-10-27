using BankApp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BankApp.Web.Pages.Admin.Users
{
    [Authorize(Roles = Roles.Admin)]
    public class IndexModel : PageModel
    {
        
    }
}
