using System.ComponentModel.DataAnnotations;

namespace UserLoginSystem.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Full Name is Required")]
    [Display(Name = " Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is Required")]
    [EmailAddress(ErrorMessage = "Enter a valid Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password)]
    [MinLength(8, ErrorMessage = "password must contain at least 8 characters")]
    public string Password {get; set ;} = string.Empty;

    [Required(ErrorMessage = "Confirm password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}