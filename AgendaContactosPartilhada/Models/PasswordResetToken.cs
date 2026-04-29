using System;
using System.ComponentModel.DataAnnotations;

namespace AgendaContactosPartilhada.Models
{
    public class PasswordResetToken
    {
        public int Id { get; set; }

        [Required]
        public string Token { get; set; } = string.Empty;

        public DateTime ExpirationDate { get; set; }

        public bool IsUsed { get; set; } = false;

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}