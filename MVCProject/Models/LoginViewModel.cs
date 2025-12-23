using System.ComponentModel.DataAnnotations;

namespace MVCProject.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Please enter your username.")]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your password.")]
        [DataType(DataType.Password)]
        [MaxLength(200)]
        public string Password { get; set; } = string.Empty;

        // Optional: used to show login failure messages
        public string? ErrorMessage { get; set; }
    }
}