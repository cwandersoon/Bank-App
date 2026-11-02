using System.Text.Json;

namespace BankApp.SuspiciousTransactions
{
    public class LastRunStore
    {
        private readonly string _filePath;
        private Dictionary<string, int> _lastIds;

        public LastRunStore(string lastRunFilePath)
        {
            _filePath = lastRunFilePath;

            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                _lastIds = JsonSerializer.Deserialize<Dictionary<string, int>>(json) ?? new();
            }
            else
            {
                _lastIds = new Dictionary<string, int>();
            }
        }

        public int GetLastTransactionId(string country)
        {
            return _lastIds.GetValueOrDefault(country, 0);
        }

        public void Save(string country, int transactionId)
        {
            _lastIds[country] = transactionId;
            File.WriteAllText(_filePath, JsonSerializer.Serialize(_lastIds, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}
