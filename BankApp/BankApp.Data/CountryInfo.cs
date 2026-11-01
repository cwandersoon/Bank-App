namespace BankApp.Data
{
    public class CountryInfo
    {
        public string Name { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string Telephonecountrycode { get; set; } = string.Empty;
        public static List<CountryInfo> Countries { get; } = new List<CountryInfo>
        {
            new CountryInfo { Name = "Denmark", CountryCode = "DK", Telephonecountrycode = "45" },
            new CountryInfo { Name = "Finland", CountryCode = "FI", Telephonecountrycode = "358" },
            new CountryInfo { Name = "Norway", CountryCode = "NO", Telephonecountrycode = "47" },
            new CountryInfo { Name = "Sweden", CountryCode = "SE", Telephonecountrycode = "46" },
        };

        public static CountryInfo? GetCountryByCode(string countryCode)
        {
            if (string.IsNullOrEmpty(countryCode))
                return null;

            return Countries.FirstOrDefault(c => c.CountryCode == countryCode);
        }

        public static CountryInfo? GetCountryByName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return Countries.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
