namespace BankApp.Data.DTOs
{
    public class UserFormDto
    {
        public string Email { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}
