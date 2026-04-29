using System.ComponentModel.DataAnnotations;

namespace AgendaContactosPartilhada.ViewModels
{
    public class ResetPasswordViewModel
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Nova Password")]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "A password e a confirmação não coincidem.")]
        [Display(Name = "Confirmar Nova Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}