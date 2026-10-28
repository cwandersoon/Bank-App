namespace BankApp.Data.DTOs
{
    public class CustomerFormDto
    {
        public string Givenname { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Streetaddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Zipcode { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public DateOnly? Birthday { get; set; }
        public string? NationalId { get; set; }
        public string? Telephonenumber { get; set; }
        public string? Emailaddress { get; set; }
    }
}
