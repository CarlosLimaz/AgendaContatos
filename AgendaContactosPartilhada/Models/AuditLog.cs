using System;

namespace AgendaContactosPartilhada.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        public string Action { get; set; } // Criar, Editar, Eliminar

        public string Entity { get; set; } // Contact, User, Group

        public int EntityId { get; set; }

        public int UserId { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;
    }
}