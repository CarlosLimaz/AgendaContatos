using System.ComponentModel.DataAnnotations;

namespace AgendaContactosPartilhada.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        public bool Ativo { get; set; } = true;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public int RoleId { get; set; }
        public Role? Role { get; set; }

        public int? GroupId { get; set; }
        public Group? Group { get; set; }

        public ICollection<Contact>? ContactsCriados { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
    }
}