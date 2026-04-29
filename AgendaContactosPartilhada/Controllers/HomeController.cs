using AgendaContactosPartilhada.Data;
using Microsoft.AspNetCore.Mvc;

namespace AgendaContactosPartilhada.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            ViewBag.TotalContacts = _context.Contacts.Count();
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalGroups = _context.Groups.Count();
            ViewBag.TotalPessoais = _context.Contacts.Count(c => c.TipoClassificacao == "Pessoal");
            ViewBag.TotalProfissionais = _context.Contacts.Count(c => c.TipoClassificacao == "Profissional");
            ViewBag.TotalPartilhados = _context.Contacts.Count(c => c.IsShared);
            ViewBag.TotalFavoritos = _context.Contacts.Count(c => c.IsFavorite);

            return View();
        }
    }
}