using BankApp.Web.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BankApp.Web.ViewModels
{
    public class UserEditViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [RegularExpression(ValidationPatterns.Email, ErrorMessage = "Please enter a valid email address, e.g. name@example.com.")]
        [StringLength(256, ErrorMessage = "{0} can be at most {1} characters.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        [Display(Name = "New password")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "The passwords do not match.")]
        [Display(Name = "Confirm password")]
        public string? ConfirmNewPassword { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [RegularExpression("^(" + Data.Roles.Admin + "|" + Data.Roles.Cashier + ")$", ErrorMessage = "Please choose a valid role.")]
        [Display(Name = "Role")]
        public string Role { get; set; } = string.Empty;

        [ValidateNever]
        public List<SelectListItem> Roles { get; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "", Text = "Choose a role" },
            new SelectListItem { Value = Data.Roles.Admin, Text = Data.Roles.Admin },
            new SelectListItem { Value = Data.Roles.Cashier, Text = Data.Roles.Cashier }
        };
    }
}
