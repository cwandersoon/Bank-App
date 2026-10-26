namespace BankApp.Web.ViewModels
{
    public class AccountDetailsViewModel
    {
        public int AccountId { get; set; }
        public decimal Balance { get; set; }
        public DateOnly Created { get; set; }
        public string Frequency { get; set; } = string.Empty;
        public int TransactionCount { get; set; }
    }
}
