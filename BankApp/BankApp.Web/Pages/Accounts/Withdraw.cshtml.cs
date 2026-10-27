using BankApp.Data;
using BankApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BankApp.Web.Pages.Accounts
{
    [Authorize(Roles = Roles.Admin + "," + Roles.Cashier)]
    public class WithdrawModel : PageModel
    {
        private readonly IAccountService _accountService;
        public int AccountId { get; set; }
        public decimal Balance { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter an amount.")]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be between 0.01 and 1,000,000.")]
        public decimal? Amount { get; set; }

        public WithdrawModel(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!await LoadAccountAsync(id))
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
            {
                await LoadAccountAsync(id);
                return Page();
            }

            var result = await _accountService.WithdrawAsync(id, Amount!.Value);

            if (result == ErrorCode.OK)
            {
                TempData["SuccessMessage"] = $"Withdrew {Amount:N2} from account number {id}.";
                return RedirectToPage("/Accounts/Details", new { id });
            }

            var message = result switch
            {
                ErrorCode.BalanceTooLow => "Insufficient funds. You cannot withdraw more than the balance.",
                ErrorCode.IncorrectAmount => "Please enter a valid amount with at most two decimals.",
                ErrorCode.AccountNotFound => "The account does not exist.",
                _ => "Something went wrong. Please try again."
            };
            ModelState.AddModelError(nameof(Amount), message);

            await LoadAccountAsync(id);
            return Page();
        }

        private async Task<bool> LoadAccountAsync(int id)
        {
            var account = await _accountService.GetAccountDetailsAsync(id);
            if (account == null)
                return false;

            AccountId = account.AccountId;
            Balance = account.Balance;
            return true;
        }
    }
}
