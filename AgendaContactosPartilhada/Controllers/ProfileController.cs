using AgendaContactosPartilhada.Data;
using AgendaContactosPartilhada.Services;
using AgendaContactosPartilhada.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaContactosPartilhada.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordService _passwordService;
        private readonly NotificationService _notificationService;

        public ProfileController(
            ApplicationDbContext context,
            PasswordService passwordService,
            NotificationService notificationService)
        {
            _context = context;
            _passwordService = passwordService;
            _notificationService = notificationService;
        }

        private int? GetLoggedUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetLoggedUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Group)
                .FirstOrDefaultAsync(u => u.Id == userId.Value);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var vm = new ProfileViewModel
            {
                Id = user.Id,
                Nome = user.Nome,
                Email = user.Email,
                RoleName = user.Role?.Nome ?? "",
                GroupName = user.Group?.Nome
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
        {
            var userId = GetLoggedUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Group)
                .FirstOrDefaultAsync(u => u.Id == userId.Value);

            if (user == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                model.RoleName = user.Role?.Nome ?? "";
                model.GroupName = user.Group?.Nome;
                TempData["Error"] = "Não foi possível atualizar o perfil.";
                return View("Index", model);
            }

            user.Nome = model.Nome;
            user.Email = model.Email;

            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("UserName", user.Nome);
            HttpContext.Session.SetString("UserEmail", user.Email);

            _notificationService.Create(user.Id, "Perfil atualizado", "Os dados do teu perfil foram atualizados com sucesso.");
            TempData["Success"] = "Perfil atualizado com sucesso!";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ProfileViewModel model)
        {
            var userId = GetLoggedUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Group)
                .FirstOrDefaultAsync(u => u.Id == userId.Value);

            if (user == null)
                return RedirectToAction("Login", "Account");

            model.RoleName = user.Role?.Nome ?? "";
            model.GroupName = user.Group?.Nome;
            model.Nome = user.Nome;
            model.Email = user.Email;

            if (string.IsNullOrWhiteSpace(model.CurrentPassword) ||
                string.IsNullOrWhiteSpace(model.NewPassword) ||
                string.IsNullOrWhiteSpace(model.ConfirmNewPassword))
            {
                TempData["Error"] = "Preenche todos os campos da password.";
                return View("Index", model);
            }

            if (!_passwordService.VerifyPassword(model.CurrentPassword, user.PasswordHash))
            {
                TempData["Error"] = "A password atual está incorreta.";
                return View("Index", model);
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Não foi possível alterar a password.";
                return View("Index", model);
            }

            user.PasswordHash = _passwordService.HashPassword(model.NewPassword);
            await _context.SaveChangesAsync();

            _notificationService.Create(user.Id, "Password alterada", "A tua password foi alterada com sucesso.");
            TempData["Success"] = "Password alterada com sucesso!";

            return RedirectToAction(nameof(Index));
        }
    }
}