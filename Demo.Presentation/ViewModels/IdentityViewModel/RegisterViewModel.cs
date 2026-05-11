using System.ComponentModel.DataAnnotations;

namespace Demo.Presentation.ViewModels.IdentityViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "First Name Can't be null")]
        [MaxLength(50)]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last Name Can't be null")]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "User Name Can't be null")]
        [MaxLength(50)]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email Can't be null")]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password Can't be null")]
        [MaxLength(50)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Confirm Password Can't be null")]
        [Compare(nameof(Password), ErrorMessage = "Password and Confirm Password do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        public bool IsAgree { get; set; }
    }
}