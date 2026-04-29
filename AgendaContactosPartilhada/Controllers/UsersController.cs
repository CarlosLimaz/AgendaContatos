using AgendaContactosPartilhada.Data;
using AgendaContactosPartilhada.Models;
using AgendaContactosPartilhada.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace AgendaContactosPartilhada.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordService _passwordService;

        public UsersController(ApplicationDbContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Administrador";
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            var users = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Group)
                .ToListAsync();

            return View(users);
        }

        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            ViewBag.RoleId = new SelectList(_context.Roles, "Id", "Nome");
            ViewBag.GroupId = new SelectList(_context.Groups, "Id", "Nome");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user, string password)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                user.PasswordHash = _passwordService.HashPassword(password);
                user.DataCriacao = DateTime.Now;

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Utilizador criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Não foi possível criar o utilizador.";
            ViewBag.RoleId = new SelectList(_context.Roles, "Id", "Nome", user.RoleId);
            ViewBag.GroupId = new SelectList(_context.Groups, "Id", "Nome", user.GroupId);

            return View(user);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            ViewBag.RoleId = new SelectList(_context.Roles, "Id", "Nome", user.RoleId);
            ViewBag.GroupId = new SelectList(_context.Groups, "Id", "Nome", user.GroupId);

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(User user)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                var userDb = await _context.Users.FindAsync(user.Id);
                if (userDb == null) return NotFound();

                userDb.Nome = user.Nome;
                userDb.Email = user.Email;
                userDb.RoleId = user.RoleId;
                userDb.GroupId = user.GroupId;
                userDb.Ativo = user.Ativo;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Utilizador atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Não foi possível atualizar o utilizador.";
            ViewBag.RoleId = new SelectList(_context.Roles, "Id", "Nome", user.RoleId);
            ViewBag.GroupId = new SelectList(_context.Groups, "Id", "Nome", user.GroupId);

            return View(user);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Group)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Utilizador eliminado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}