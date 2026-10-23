namespace BankApp.Web.ViewModels
{
    public class CountryStatisticsViewModel
    {
        public string Country { get; set; } = string.Empty;
        public int NumberOfCustomers { get; set; }
        public int NumberOfAccounts { get; set; }
        public decimal TotalBalance { get; set; }
    }
}
