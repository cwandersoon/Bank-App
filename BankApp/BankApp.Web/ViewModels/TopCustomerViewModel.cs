namespace BankApp.Web.ViewModels
{
    public class TopCustomerViewModel
    {
        public int CustomerId { get; set; }
        public string Givenname { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int NumberOfAccounts { get; set; }
        public decimal TotalBalance { get; set; }
        public string FullName => $"{Givenname} {Surname}";
    }
}
