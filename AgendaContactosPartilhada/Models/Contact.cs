using System.ComponentModel.DataAnnotations;

namespace AgendaContactosPartilhada.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string? Telefone { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(150)]
        public string? Empresa { get; set; }

        [StringLength(100)]
        public string? Cargo { get; set; }

        [Required]
        [StringLength(30)]
        public string TipoClassificacao { get; set; } = "Pessoal";

        public bool IsShared { get; set; } = false;

        public bool IsFavorite { get; set; } = false;

        [StringLength(500)]
        public string? Observacoes { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public DateTime? DataAtualizacao { get; set; }

        public int CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }

        public int? GroupId { get; set; }
        public Group? Group { get; set; }
    }
}