using AgendaContactosPartilhada.Data;
using AgendaContactosPartilhada.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace AgendaContactosPartilhada.Controllers
{
    public class GroupsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GroupsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Administrador";
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            return View(await _context.Groups.ToListAsync());
        }

        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Group group)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                _context.Add(group);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Grupo criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Não foi possível criar o grupo.";
            return View(group);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            var group = await _context.Groups.FindAsync(id);
            if (group == null) return NotFound();

            return View(group);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Group group)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                _context.Update(group);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Grupo atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Não foi possível atualizar o grupo.";
            return View(group);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            var group = await _context.Groups.FindAsync(id);
            if (group == null) return NotFound();

            return View(group);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            var group = await _context.Groups.FindAsync(id);
            if (group == null) return NotFound();

            _context.Groups.Remove(group);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Grupo eliminado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}