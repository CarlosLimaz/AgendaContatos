using System;
using System.ComponentModel.DataAnnotations;

namespace AgendaContactosPartilhada.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Mensagem { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}