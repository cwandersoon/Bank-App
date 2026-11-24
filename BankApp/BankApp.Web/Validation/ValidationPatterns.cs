namespace BankApp.Web.Validation
{
    public static class ValidationPatterns
    {
        public const string Name = @"^\s*[A-Za-zÀ-ÖØ-öø-ÿ]+([ '\-][A-Za-zÀ-ÖØ-öø-ÿ]+)*\s*$";
        public const string StreetAddress = @"^\s*(?=.*[A-Za-zÀ-ÖØ-öø-ÿ])[A-Za-zÀ-ÖØ-öø-ÿ0-9 .,'/\-]+\s*$";
        public const string PostalCode = @"^\s*([0-9]{4,5}|[0-9]{3} [0-9]{2})\s*$";
        public const string Phone = @"^\s*[0-9][0-9 \-]{4,24}\s*$";
        public const string Email = @"^\s*[^@\s]+@[^@\s]+\.[^@\s]+\s*$";
        public const string NationalId = @"^\s*[0-9A-Za-z+\-]+\s*$";
        public const string Gender = "^(male|female)$";
    }
}