using System.ComponentModel.DataAnnotations;

namespace AgendaContactosPartilhada.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}