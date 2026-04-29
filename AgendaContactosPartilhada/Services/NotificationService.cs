using AgendaContactosPartilhada.Data;
using AgendaContactosPartilhada.Models;

namespace AgendaContactosPartilhada.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Create(int userId, string titulo, string mensagem)
        {
            var notification = new Notification
            {
                UserId = userId,
                Titulo = titulo,
                Mensagem = mensagem,
                IsRead = false,
                DataCriacao = DateTime.Now
            };

            _context.Notifications.Add(notification);
            _context.SaveChanges();
        }
    }
}