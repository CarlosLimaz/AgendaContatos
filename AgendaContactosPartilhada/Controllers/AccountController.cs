using AgendaContactosPartilhada.Data;
using AgendaContactosPartilhada.Models;
using AgendaContactosPartilhada.Services;
using AgendaContactosPartilhada.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaContactosPartilhada.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordService _passwordService;

        public AccountController(ApplicationDbContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Group)
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.Ativo);

            if (user == null || !_passwordService.VerifyPassword(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Email ou password inválidos.");
                TempData["Error"] = "Credenciais inválidas.";
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Nome);
            HttpContext.Session.SetString("UserRole", user.Role?.Nome ?? "");
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetInt32("UserGroupId", user.GroupId ?? 0);

            TempData["Success"] = $"Bem-vindo, {user.Nome}!";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            TempData["Error"] = "Não tens permissão para aceder a este recurso.";
            return View();
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email && u.Ativo);

            if (user == null)
            {
                TempData["Error"] = "Não existe nenhuma conta ativa com esse email.";
                return View(model);
            }

            var token = Guid.NewGuid().ToString();

            var resetToken = new PasswordResetToken
            {
                Token = token,
                UserId = user.Id,
                ExpirationDate = DateTime.Now.AddMinutes(30),
                IsUsed = false
            };

            _context.PasswordResetTokens.Add(resetToken);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Pedido de recuperação criado com sucesso.";

            return RedirectToAction(nameof(ResetPassword), new { token = token });
        }

        public async Task<IActionResult> ResetPassword(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                TempData["Error"] = "Token inválido.";
                return RedirectToAction(nameof(Login));
            }

            var resetToken = await _context.PasswordResetTokens
                .FirstOrDefaultAsync(t => t.Token == token && !t.IsUsed);

            if (resetToken == null || resetToken.ExpirationDate < DateTime.Now)
            {
                TempData["Error"] = "O link de recuperação é inválido ou expirou.";
                return RedirectToAction(nameof(Login));
            }

            var vm = new ResetPasswordViewModel
            {
                Token = token
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var resetToken = await _context.PasswordResetTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == model.Token && !t.IsUsed);

            if (resetToken == null || resetToken.ExpirationDate < DateTime.Now)
            {
                TempData["Error"] = "O link de recuperação é inválido ou expirou.";
                return RedirectToAction(nameof(Login));
            }

            resetToken.User!.PasswordHash = _passwordService.HashPassword(model.NewPassword);
            resetToken.IsUsed = true;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Password redefinida com sucesso.";
            return RedirectToAction(nameof(Login));
        }
    }
}