using BankApp.Data;
using BankApp.Services;

namespace BankApp.SuspiciousTransactions
{
    public class SuspiciousTransactionRunner
    {
        private readonly ISuspiciousTransactionService _suspiciousTransactionService;

        public SuspiciousTransactionRunner(ISuspiciousTransactionService suspiciousTransactionService)
        {
            _suspiciousTransactionService = suspiciousTransactionService;
        }

        public async Task RunAsync(string reportFolder)
        {
            Directory.CreateDirectory(reportFolder);
            var lastRunStore = new LastRunStore(Path.Combine(reportFolder, "lastrun.json"));
            var latestId = await _suspiciousTransactionService.GetLatestTransactionIdAsync();

            foreach (var country in CountryInfo.Countries)
            {
                var lastTransactionId = lastRunStore.GetLastTransactionId(country.Name);
                Console.WriteLine($"Checking {country.Name} (transactions {lastTransactionId + 1} - {latestId})...");

                var suspiciousTransactions = await _suspiciousTransactionService.GetSuspiciousTransactionsAsync(country.Name, lastTransactionId, latestId);
                var path = ReportWriter.WriteReport(reportFolder, country.Name, lastTransactionId, latestId, suspiciousTransactions);
                lastRunStore.Save(country.Name, latestId);

                Console.WriteLine($" {suspiciousTransactions.Count} Suspicious transactions found -> {path}");
            }
        }
    }
}