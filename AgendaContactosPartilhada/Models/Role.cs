using System.ComponentModel.DataAnnotations;

namespace AgendaContactosPartilhada.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nome { get; set; } = string.Empty;

        public ICollection<User>? Users { get; set; }
    }
}