using System.ComponentModel.DataAnnotations;

namespace EduTrack.Web.Mvc.Models
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(50)]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        // Регулярний вираз для RFC 822 Email
        [RegularExpression(@"^[\w!#$%&'*+\-/=?\^_`{|}~]+(\.[\w!#$%&'*+\-/=?\^_`{|}~]+)*@((([\-\w]+\.)+[a-zA-Z]{2,4})|(([0-9]{1,3}\.){3}[0-9]{1,3}))$", ErrorMessage = "Invalid Email format")]
        public string Email { get; set; } = string.Empty;

        [Required]
        // Регулярний вираз для українського формату: +380...
        [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Phone must be in format +380XXXXXXXXX")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [StringLength(16, MinimumLength = 8)]
        [DataType(DataType.Password)]
        // Пароль: 1 цифра, 1 символ, 1 велика літера
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,16}$", 
            ErrorMessage = "Password must have 1 digit, 1 special sign, 1 capital letter (8-16 chars)")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}