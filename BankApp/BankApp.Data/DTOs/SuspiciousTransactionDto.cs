namespace BankApp.Data.DTOs
{
    public class SuspiciousTransactionDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int AccountId { get; set; }
        public int TransactionId { get; set; }
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
