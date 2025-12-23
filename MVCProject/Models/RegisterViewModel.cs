using System.ComponentModel.DataAnnotations;

namespace MVCProject.ViewModel
{
    public class RegisterViewModel
    {
        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public int RoleId { get; set; }
    }
}