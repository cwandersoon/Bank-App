using BankApp.Data.DTOs;
using BankApp.Services;
using System.Text;

namespace BankApp.SuspiciousTransactions
{
    public static class ReportWriter
    {
        public static string WriteReport(string folder, string country, int afterTransactionId, int upToTransactionId, List<SuspiciousTransactionDto> transactions)
        {
            var report = new StringBuilder();
            report.AppendLine($"Suspicious transactions - {country}");
            report.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine($"Checked transaction ids: {afterTransactionId + 1} - {upToTransactionId}");
            report.AppendLine($"Rules: single transaction over {SuspiciousTransactionService.SingleTransactionLimit:N0}, " +
                              $"or total over {SuspiciousTransactionService.TotalLimit:N0} in the last {SuspiciousTransactionService.WindowHours} hours");
            report.AppendLine();

            var customers = transactions.GroupBy(t => new { t.CustomerId, t.CustomerName }).ToList();

            if (customers.Count == 0)
            {
                report.AppendLine("No new suspicious transactions found.");
            }

            foreach (var customer in customers)
            {
                report.AppendLine($"Customer: {customer.Key.CustomerName} (id: {customer.Key.CustomerId})");
                report.AppendLine($"  {"Account",-10}{"Transaction",-13}{"Date",-15}{"Amount",14}{"  Reason"}");

                foreach (var transaction in customer)
                {
                    report.AppendLine($"  {transaction.AccountId,-10}{transaction.TransactionId,-13}{transaction.Date,-15:yyyy-MM-dd}{transaction.Amount,14:N2}  {transaction.Reason}");
                }
                report.AppendLine();
            }

            report.AppendLine($"Total suspicious Customers: {customers.Count}, Total suspicious transactions: {transactions.Count}");

            var filepath = Path.Combine(folder, $"{country}_{DateTime.Now:yyyy-MM-dd_HHmmss}.txt");

            File.WriteAllText(filepath, report.ToString());

            return filepath;
        }
    }
}
