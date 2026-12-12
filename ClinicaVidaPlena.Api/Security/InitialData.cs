using ClinicaVidaPlena.Domain.Entities;
using ClinicaVidaPlena.Domain.Enums;
using ClinicaVidaPlena.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace ClinicaVidaPlena.Api.Security;
public static class InitialData
{
    public static async Task RunAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ClinicaDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher<Usuario>>();
        const string email = "admin@vidaplena.local";
        if (!await db.Usuarios.AnyAsync(u => u.Email == email))
        {
            var password = Environment.GetEnvironmentVariable("CLINICA_BOOTSTRAP_PASSWORD");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 12) throw new InvalidOperationException("Senha inicial deve conter ao menos 12 caracteres.");
            var user = new Usuario { Nome = "Administrador", Email = email, Perfil = PerfilUsuario.Administrador };
            user.SenhaHash = hasher.HashPassword(user, password);
            db.Usuarios.Add(user);
        }
        foreach (var name in new[] { "Centro", "Norte", "Sul", "Leste" })
        {
            var nome = "Unidade " + name;
            if (!await db.Unidades.AnyAsync(u => u.Nome == nome)) db.Unidades.Add(new Unidade { Nome = nome, Endereco = "Endereco ficticio - " + name });
        }
        await db.SaveChangesAsync();
        Console.WriteLine("Administrador e quatro unidades: dados iniciais verificados.");
    }
}
