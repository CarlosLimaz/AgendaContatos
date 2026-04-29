using AgendaContactosPartilhada.Data;
using AgendaContactosPartilhada.Models;
using AgendaContactosPartilhada.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AgendaContactosPartilhada.Controllers
{
    public class ContactsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ContactAccessService _accessService;
        private readonly AuditService _auditService;
        private readonly NotificationService _notificationService;

        public ContactsController(
            ApplicationDbContext context,
            ContactAccessService accessService,
            AuditService auditService,
            NotificationService notificationService)
        {
            _context = context;
            _accessService = accessService;
            _auditService = auditService;
            _notificationService = notificationService;
        }

        private int? GetLoggedUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        private async Task<User?> GetLoggedUserAsync()
        {
            var userId = GetLoggedUserId();
            if (userId == null) return null;

            return await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Group)
                .FirstOrDefaultAsync(u => u.Id == userId.Value);
        }

        private IActionResult RedirectToLogin()
        {
            return RedirectToAction("Login", "Account");
        }

        public async Task<IActionResult> Index(
            string pesquisa,
            string tipoClassificacao,
            int? groupId,
            bool? isShared,
            bool onlyFavorites = false,
            int page = 1)
        {
            var loggedUser = await GetLoggedUserAsync();
            if (loggedUser == null) return RedirectToLogin();

            int pageSize = 10;

            var contacts = await _context.Contacts
                .Include(c => c.Group)
                .Include(c => c.CreatedByUser)
                .ToListAsync();

            var allowedContacts = contacts
                .Where(c => _accessService.PodeVer(loggedUser, c))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(pesquisa))
            {
                allowedContacts = allowedContacts.Where(c =>
                    c.Nome.Contains(pesquisa, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrWhiteSpace(c.Email) && c.Email.Contains(pesquisa, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(c.Telefone) && c.Telefone.Contains(pesquisa, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(c.Empresa) && c.Empresa.Contains(pesquisa, StringComparison.OrdinalIgnoreCase)));
            }

            if (!string.IsNullOrWhiteSpace(tipoClassificacao))
            {
                allowedContacts = allowedContacts.Where(c => c.TipoClassificacao == tipoClassificacao);
            }

            if (groupId.HasValue)
            {
                allowedContacts = allowedContacts.Where(c => c.GroupId == groupId.Value);
            }

            if (isShared.HasValue)
            {
                allowedContacts = allowedContacts.Where(c => c.IsShared == isShared.Value);
            }

            if (onlyFavorites)
            {
                allowedContacts = allowedContacts.Where(c => c.IsFavorite);
            }

            var total = allowedContacts.Count();

            var pagedContacts = allowedContacts
                .OrderByDescending(c => c.IsFavorite)
                .ThenBy(c => c.Nome)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Pesquisa = pesquisa;
            ViewBag.TipoClassificacao = tipoClassificacao;
            ViewBag.GroupId = new SelectList(_context.Groups.OrderBy(g => g.Nome), "Id", "Nome", groupId);
            ViewBag.IsShared = isShared;
            ViewBag.OnlyFavorites = onlyFavorites;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.CurrentPage = page;

            return View(pagedContacts);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var loggedUser = await GetLoggedUserAsync();
            if (loggedUser == null) return RedirectToLogin();

            var contact = await _context.Contacts
                .Include(c => c.Group)
                .Include(c => c.CreatedByUser)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contact == null) return NotFound();

            if (!_accessService.PodeVer(loggedUser, contact))
                return RedirectToAction("AccessDenied", "Account");

            return View(contact);
        }

        public async Task<IActionResult> Create()
        {
            var loggedUser = await GetLoggedUserAsync();
            if (loggedUser == null) return RedirectToLogin();

            CarregarGrupos();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contact contact)
        {
            var loggedUser = await GetLoggedUserAsync();
            if (loggedUser == null) return RedirectToLogin();

            if (ModelState.IsValid)
            {
                contact.CreatedByUserId = loggedUser.Id;
                contact.DataCriacao = DateTime.Now;

                if (contact.TipoClassificacao == "Pessoal")
                {
                    contact.IsShared = false;
                    contact.GroupId = null;
                }
                else if (contact.TipoClassificacao == "Profissional" && contact.IsShared)
                {
                    contact.GroupId = loggedUser.GroupId;
                }

                _context.Contacts.Add(contact);
                await _context.SaveChangesAsync();

                _auditService.Log("Criar", "Contact", contact.Id, loggedUser.Id);
                _notificationService.Create(loggedUser.Id, "Contacto criado", $"O contacto '{contact.Nome}' foi criado com sucesso.");
                TempData["Success"] = "Contacto criado com sucesso!";

                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Não foi possível criar o contacto. Verifica os dados.";
            CarregarGrupos();
            return View(contact);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var loggedUser = await GetLoggedUserAsync();
            if (loggedUser == null) return RedirectToLogin();

            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return NotFound();

            if (!_accessService.PodeEditar(loggedUser, contact))
                return RedirectToAction("AccessDenied", "Account");

            CarregarGrupos();
            return View(contact);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contact contact)
        {
            if (id != contact.Id) return NotFound();

            var loggedUser = await GetLoggedUserAsync();
            if (loggedUser == null) return RedirectToLogin();

            var contactDb = await _context.Contacts.FindAsync(id);
            if (contactDb == null) return NotFound();

            if (!_accessService.PodeEditar(loggedUser, contactDb))
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                contactDb.Nome = contact.Nome;
                contactDb.Telefone = contact.Telefone;
                contactDb.Email = contact.Email;
                contactDb.Empresa = contact.Empresa;
                contactDb.Cargo = contact.Cargo;
                contactDb.TipoClassificacao = contact.TipoClassificacao;
                contactDb.Observacoes = contact.Observacoes;
                contactDb.IsShared = contact.IsShared;
                contactDb.IsFavorite = contact.IsFavorite;
                contactDb.GroupId = contact.GroupId;
                contactDb.DataAtualizacao = DateTime.Now;

                if (contactDb.TipoClassificacao == "Pessoal")
                {
                    contactDb.IsShared = false;
                    contactDb.GroupId = null;
                }
                else if (contactDb.TipoClassificacao == "Profissional" && contactDb.IsShared)
                {
                    if (loggedUser.Role?.Nome != "Administrador")
                        contactDb.GroupId = loggedUser.GroupId;
                }

                await _context.SaveChangesAsync();

                _auditService.Log("Editar", "Contact", contactDb.Id, loggedUser.Id);
                _notificationService.Create(loggedUser.Id, "Contacto atualizado", $"O contacto '{contactDb.Nome}' foi atualizado.");
                TempData["Success"] = "Contacto atualizado com sucesso!";

                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Não foi possível atualizar o contacto.";
            CarregarGrupos();
            return View(contact);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var loggedUser = await GetLoggedUserAsync();
            if (loggedUser == null) return RedirectToLogin();

            var contact = await _context.Contacts
                .Include(c => c.Group)
                .Include(c => c.CreatedByUser)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contact == null) return NotFound();

            if (!_accessService.PodeEliminar(loggedUser, contact))
                return RedirectToAction("AccessDenied", "Account");

            return View(contact);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loggedUser = await GetLoggedUserAsync();
            if (loggedUser == null) return RedirectToLogin();

            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return NotFound();

            if (!_accessService.PodeEliminar(loggedUser, contact))
                return RedirectToAction("AccessDenied", "Account");

            _auditService.Log("Eliminar", "Contact", contact.Id, loggedUser.Id);
            _notificationService.Create(loggedUser.Id, "Contacto eliminado", $"O contacto '{contact.Nome}' foi eliminado.");

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Contacto eliminado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(int id)
        {
            var loggedUser = await GetLoggedUserAsync();
            if (loggedUser == null) return RedirectToLogin();

            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return NotFound();

            if (!_accessService.PodeVer(loggedUser, contact))
                return RedirectToAction("AccessDenied", "Account");

            contact.IsFavorite = !contact.IsFavorite;
            contact.DataAtualizacao = DateTime.Now;

            await _context.SaveChangesAsync();

            _auditService.Log("Favorito", "Contact", contact.Id, loggedUser.Id);
            _notificationService.Create(
                loggedUser.Id,
                "Favoritos atualizados",
                contact.IsFavorite
                    ? $"O contacto '{contact.Nome}' foi marcado como favorito."
                    : $"O contacto '{contact.Nome}' foi removido dos favoritos.");

            TempData["Success"] = contact.IsFavorite
                ? "Contacto marcado como favorito!"
                : "Contacto removido dos favoritos!";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ExportExcel()
        {
            var contacts = await _context.Contacts
                .Include(c => c.Group)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Contactos");

            worksheet.Cell(1, 1).Value = "Nome";
            worksheet.Cell(1, 2).Value = "Telefone";
            worksheet.Cell(1, 3).Value = "Email";
            worksheet.Cell(1, 4).Value = "Empresa";
            worksheet.Cell(1, 5).Value = "Classificação";
            worksheet.Cell(1, 6).Value = "Favorito";

            int row = 2;

            foreach (var c in contacts)
            {
                worksheet.Cell(row, 1).Value = c.Nome;
                worksheet.Cell(row, 2).Value = c.Telefone;
                worksheet.Cell(row, 3).Value = c.Email;
                worksheet.Cell(row, 4).Value = c.Empresa;
                worksheet.Cell(row, 5).Value = c.TipoClassificacao;
                worksheet.Cell(row, 6).Value = c.IsFavorite ? "Sim" : "Não";
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Contactos.xlsx");
        }

        public async Task<IActionResult> ExportPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var contacts = await _context.Contacts
                .Include(c => c.Group)
                .Include(c => c.CreatedByUser)
                .OrderByDescending(c => c.IsFavorite)
                .ThenBy(c => c.Nome)
                .ToListAsync();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(25);

                    page.Header().Column(column =>
                    {
                        column.Item().Text("Lista de Contactos").FontSize(20).Bold();
                        column.Item().Text($"Gerado em {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10).FontColor(Colors.Grey.Darken1);
                    });

                    page.Content().PaddingVertical(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Nome").Bold();
                            header.Cell().Element(CellStyle).Text("Telefone").Bold();
                            header.Cell().Element(CellStyle).Text("Email").Bold();
                            header.Cell().Element(CellStyle).Text("Empresa").Bold();
                            header.Cell().Element(CellStyle).Text("Tipo").Bold();
                            header.Cell().Element(CellStyle).Text("Fav.").Bold();
                        });

                        foreach (var c in contacts)
                        {
                            table.Cell().Element(CellStyle).Text(c.Nome);
                            table.Cell().Element(CellStyle).Text(c.Telefone ?? "");
                            table.Cell().Element(CellStyle).Text(c.Email ?? "");
                            table.Cell().Element(CellStyle).Text(c.Empresa ?? "");
                            table.Cell().Element(CellStyle).Text(c.TipoClassificacao);
                            table.Cell().Element(CellStyle).Text(c.IsFavorite ? "Sim" : "Não");
                        }

                        static IContainer CellStyle(IContainer container)
                        {
                            return container
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .PaddingVertical(6)
                                .PaddingHorizontal(4);
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("AgendaContactosPartilhada - ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });

            var pdfBytes = document.GeneratePdf();

            return File(pdfBytes, "application/pdf", "Contactos.pdf");
        }

        private void CarregarGrupos()
        {
            ViewBag.GroupId = new SelectList(_context.Groups.OrderBy(g => g.Nome), "Id", "Nome");
        }
    }
}