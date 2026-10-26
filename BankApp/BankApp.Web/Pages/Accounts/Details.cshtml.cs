using AutoMapper;
using BankApp.Data;
using BankApp.Services;
using BankApp.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BankApp.Web.Pages.Accounts
{
    [Authorize(Roles = Roles.Admin + "," + Roles.Cashier)]
    public class DetailsModel : PageModel
    {
        private const int PageSize = 20;
        public AccountDetailsViewModel? Account { get; set; }
        public List<TransactionViewModel> Transactions { get; set; } = new();
        public int AccountId { get; set; }
        public bool AccountNotFound { get; set; }
        private readonly IMapper _mapper;
        private readonly IAccountService _accountService;
        public DetailsModel(IMapper mapper, IAccountService accountService)
        {
            _mapper = mapper;
            _accountService = accountService;
        }
        public async Task OnGetAsync(int id)
        {
            AccountId = id;

            var accountDto = await _accountService.GetAccountDetailsAsync(id);

            if (accountDto == null)
            {
                AccountNotFound = true;
                return;
            }
            
            var transactions = await _accountService.GetTransactionsAsync(id, 0, PageSize);

            Transactions = _mapper.Map<List<TransactionViewModel>>(transactions);
            Account = _mapper.Map<AccountDetailsViewModel>(accountDto);
        }

        public async Task<IActionResult> OnGetMoreTransactionsAsync(int id, int skip)
        {
            var transactions = await _accountService.GetTransactionsAsync(id, skip, PageSize);
            var viewModels = _mapper.Map<List<TransactionViewModel>>(transactions);

            return Partial("_TransactionRows", viewModels);
        }
    }
}
