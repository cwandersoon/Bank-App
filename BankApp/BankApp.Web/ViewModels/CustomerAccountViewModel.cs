namespace BankApp.Web.ViewModels
{
    public class CustomerAccountViewModel
    {
        public int AccountId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public DateOnly Created { get; set; }
        public decimal Balance { get; set; }
    }
}
