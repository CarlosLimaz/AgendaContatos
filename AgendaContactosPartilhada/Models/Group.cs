using System.ComponentModel.DataAnnotations;

namespace AgendaContactosPartilhada.Models
{
    public class Group
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descricao { get; set; }

        public ICollection<User>? Users { get; set; }
        public ICollection<Contact>? Contacts { get; set; }
    }
}