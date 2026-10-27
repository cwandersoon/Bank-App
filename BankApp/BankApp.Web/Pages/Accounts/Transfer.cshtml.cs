using BankApp.Data;
using BankApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BankApp.Web.Pages.Accounts
{
    [Authorize(Roles = Roles.Admin + "," + Roles.Cashier)]
    public class TransferModel : PageModel
    {
        private readonly IAccountService _accountService;
        public int AccountId { get; set; }
        public decimal Balance { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter an amount.")]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be between 0.01 and 1,000,000.")]
        public decimal? Amount { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter a recipient account number.")]
        [Range(1, int.MaxValue, ErrorMessage = "Account number not valid")]
        public int? ToAccountId { get; set; }

        public TransferModel(IAccountService accountService)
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

            var result = await _accountService.TransferAsync(id, ToAccountId!.Value, Amount!.Value);

            if (result == ErrorCode.OK)
            {
                TempData["SuccessMessage"] = $"Transferred {Amount:N2} from account number {id} to account number {ToAccountId}.";
                return RedirectToPage("/Accounts/Details", new { id });
            }

            var message = result switch
            {
                ErrorCode.BalanceTooLow => "Insufficient funds. You cannot transfer more than the balance.",
                ErrorCode.IncorrectAmount => "Please enter a valid amount with at most two decimals.",
                ErrorCode.AccountNotFound => $"Account number {ToAccountId} does not exist.",
                ErrorCode.SameAccount => $"Account number {ToAccountId} is the same as the source account number.",
                _ => "Something went wrong. Please try again."
            };
            var field = result is ErrorCode.AccountNotFound or ErrorCode.SameAccount
                ? nameof(ToAccountId)
                : nameof(Amount);
            ModelState.AddModelError(field, message);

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
