using BankApp.Data;
using BankApp.Web.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BankApp.Web.ViewModels
{
    public class CustomerFormViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} can be at most {1} characters.")]
        [RegularExpression(ValidationPatterns.Name, ErrorMessage = "{0} can only contain letters, spaces, hyphens and apostrophes.")]
        [Display(Name = "First name")]
        public string Givenname { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} can be at most {1} characters.")]
        [RegularExpression(ValidationPatterns.Name, ErrorMessage = "{0} can only contain letters, spaces, hyphens and apostrophes.")]
        [Display(Name = "Last name")]
        public string Surname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a gender.")]
        [RegularExpression(ValidationPatterns.Gender, ErrorMessage = "Please choose a valid gender.")]
        [Display(Name = "Gender")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        [RegularExpression(ValidationPatterns.StreetAddress, ErrorMessage = "{0} must contain letters and can only contain letters, digits, spaces and . , ' / -")]
        [Display(Name = "Street address")]
        public string Streetaddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} can be at most {1} characters.")]
        [RegularExpression(ValidationPatterns.Name, ErrorMessage = "{0} can only contain letters, spaces and hyphens.")]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(15, ErrorMessage = "{0} can be at most {1} characters.")]
        [RegularExpression(ValidationPatterns.PostalCode, ErrorMessage = "{0} must be 4–5 digits, e.g. 12345 or 123 45.")]
        [Display(Name = "Postal code")]
        public string Zipcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a country.")]
        [Display(Name = "Country")]
        public string CountryCode { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Date of birth")]
        public DateOnly? Birthday { get; set; }

        [StringLength(20, ErrorMessage = "{0} can be at most {1} characters.")]
        [RegularExpression(ValidationPatterns.NationalId, ErrorMessage = "{0} can only contain letters, digits, + and -.")]
        [Display(Name = "National ID")]
        public string? NationalId { get; set; }

        [StringLength(25, ErrorMessage = "{0} can be at most {1} characters.")]
        [RegularExpression(ValidationPatterns.Phone, ErrorMessage = "{0} can only contain digits, spaces and hyphens (at least 5 digits).")]
        [Display(Name = "Phone number")]
        public string? Telephonenumber { get; set; }

        [StringLength(100, ErrorMessage = "{0} can be at most {1} characters.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [RegularExpression(ValidationPatterns.Email, ErrorMessage = "Please enter a valid email address, e.g. name@example.com.")]
        [Display(Name = "Email")]
        public string? Emailaddress { get; set; }

        [ValidateNever]
        public List<SelectListItem> Countries { get; } =
            new List<SelectListItem> { new SelectListItem { Value = "", Text = "Choose a country" } }
            .Concat(CountryInfo.Countries.Select(c => new SelectListItem { Value = c.CountryCode, Text = c.Name }))
            .ToList();

        [ValidateNever]
        public List<SelectListItem> Genders { get; } =
            new List<SelectListItem> { new SelectListItem { Value = "", Text = "Choose a gender" } }
            .Concat(Enum.GetValues<Gender>()
                .Where(g => g != Data.Gender.Choose)
                .Select(g => new SelectListItem { Value = g.ToString().ToLower(), Text = g.ToString() }))
            .ToList();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (Birthday > today)
                yield return new ValidationResult("Date of birth cannot be in the future.", new[] { nameof(Birthday) });

            if (Birthday < new DateOnly(1900, 1, 1))
                yield return new ValidationResult("Date of birth cannot be before 1900.", new[] { nameof(Birthday) });

            if (!string.IsNullOrEmpty(CountryCode) && CountryInfo.GetCountryByCode(CountryCode) == null)
                yield return new ValidationResult("Please choose a valid country.", new[] { nameof(CountryCode) });
        }
    }
}

