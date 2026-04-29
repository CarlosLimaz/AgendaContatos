using System.ComponentModel.DataAnnotations;

namespace AgendaContactosPartilhada.ViewModels
{
    public class ProfileViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        public string RoleName { get; set; } = string.Empty;

        public string? GroupName { get; set; }

        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }

        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "A nova password e a confirmação não coincidem.")]
        public string? ConfirmNewPassword { get; set; }
    }
}