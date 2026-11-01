namespace BankApp.Data.DTOs
{
    public class TopCustomerDto
    {
        public int CustomerId { get; set; }
        public string Givenname { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int NumberOfAccounts { get; set; }
        public decimal TotalBalance { get; set; }
    }
}
