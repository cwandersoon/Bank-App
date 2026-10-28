using BankApp.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BankApp.Web.ViewModels
{
    public class CustomerFormViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} can be at most {1} characters.")]
        [Display(Name = "First name")]
        public string Givenname { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} can be at most {1} characters.")]
        [Display(Name = "Last name")]
        public string Surname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a gender.")]
        [Display(Name = "Gender")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} can be at most {1} characters.")]
        [Display(Name = "Address")]
        public string Streetaddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} can be at most {1} characters.")]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(15, ErrorMessage = "{0} can be at most {1} characters.")]
        [Display(Name = "Postal code")]
        public string Zipcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a country.")]
        [Display(Name = "Country")]
        public string CountryCode { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Date of birth")]
        public DateOnly? Birthday { get; set; }

        [StringLength(20, ErrorMessage = "{0} can be at most {1} characters.")]
        [RegularExpression(@"^[0-9A-Za-z+\-]+$", ErrorMessage = "{0} can only contain digits, letters, + and -.")]
        [Display(Name = "National ID")]
        public string? NationalId { get; set; }

        [StringLength(25, ErrorMessage = "{0} can be at most {1} characters.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone number")]
        public string? Telephonenumber { get; set; }

        [StringLength(100, ErrorMessage = "{0} can be at most {1} characters.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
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
    }
}

