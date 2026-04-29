using AgendaContactosPartilhada.Models;
using AgendaContactosPartilhada.Services;

namespace AgendaContactosPartilhada.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context, PasswordService passwordService)
        {
            context.Database.EnsureCreated();

            // 🔹 ROLES
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { Nome = "Administrador" },
                    new Role { Nome = "Gestor" },
                    new Role { Nome = "Colaborador" }
                );

                context.SaveChanges();
            }

            // 🔹 GROUPS
            if (!context.Groups.Any())
            {
                context.Groups.AddRange(
                    new Group { Nome = "Equipa Comercial", Descricao = "Grupo comercial" },
                    new Group { Nome = "Equipa Técnica", Descricao = "Grupo técnico" }
                );

                context.SaveChanges();
            }

            // 🔹 USERS
            if (!context.Users.Any())
            {
                var adminRole = context.Roles.First(r => r.Nome == "Administrador");
                var gestorRole = context.Roles.First(r => r.Nome == "Gestor");
                var colaboradorRole = context.Roles.First(r => r.Nome == "Colaborador");

                var grupo = context.Groups.First();

                var admin = new User
                {
                    Nome = "Administrador Sistema",
                    Email = "admin@local.com",
                    PasswordHash = passwordService.HashPassword("123456"),
                    RoleId = adminRole.Id,
                    Ativo = true,
                    DataCriacao = DateTime.Now,
                    GroupId = grupo.Id
                };

                var gestor = new User
                {
                    Nome = "Gestor Sistema",
                    Email = "gestor@local.com",
                    PasswordHash = passwordService.HashPassword("123456"),
                    RoleId = gestorRole.Id,
                    Ativo = true,
                    DataCriacao = DateTime.Now,
                    GroupId = grupo.Id
                };

                var colaborador = new User
                {
                    Nome = "Colaborador Sistema",
                    Email = "colaborador@local.com",
                    PasswordHash = passwordService.HashPassword("123456"),
                    RoleId = colaboradorRole.Id,
                    Ativo = true,
                    DataCriacao = DateTime.Now,
                    GroupId = grupo.Id
                };

                context.Users.AddRange(admin, gestor, colaborador);
                context.SaveChanges();
            }
        }
    }
}