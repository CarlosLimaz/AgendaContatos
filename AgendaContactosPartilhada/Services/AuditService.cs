using System;
using AgendaContactosPartilhada.Data;
using AgendaContactosPartilhada.Models;
namespace AgendaContactosPartilhada.Services
{
    public class AuditService
    {
        private readonly ApplicationDbContext _context;

        public AuditService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Log(string action, string entity, int entityId, int userId)
        {
            var log = new AuditLog
            {
                Action = action,
                Entity = entity,
                EntityId = entityId,
                UserId = userId,
                Date = DateTime.Now
            };

            _context.AuditLogs.Add(log);
            _context.SaveChanges();
        }
    }
}