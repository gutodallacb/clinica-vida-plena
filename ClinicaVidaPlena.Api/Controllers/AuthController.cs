using System.ComponentModel.DataAnnotations;
using ClinicaVidaPlena.Api.Security;
using ClinicaVidaPlena.Domain.Entities;
using ClinicaVidaPlena.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ClinicaVidaPlena.Api.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController(ClinicaDbContext db, IPasswordHasher<Usuario> hasher, TokenService tokens) : ControllerBase
{
    public record LoginRequest([Required, EmailAddress, MaxLength(150)] string Email, [Required, MaxLength(256)] string Senha);
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Usuarios.SingleOrDefaultAsync(u => u.Email == email && u.Ativo);
        if (user is null) return Unauthorized(new { mensagem = "E-mail ou senha incorretos. Confira os dados e tente novamente." });
        var result = hasher.VerifyHashedPassword(user, user.SenhaHash, request.Senha);
        if (result == PasswordVerificationResult.Failed) return Unauthorized(new { mensagem = "E-mail ou senha incorretos. Confira os dados e tente novamente." });
        if (result == PasswordVerificationResult.SuccessRehashNeeded) user.SenhaHash = hasher.HashPassword(user, request.Senha);
        db.Auditorias.Add(new Auditoria { UsuarioId = user.Id, Tabela = "usuarios", RegistroId = user.Id, Acao = "LOGIN" });
        await db.SaveChangesAsync();
        return Ok(new { token = tokens.Create(user), expiraEmSegundos = 1800, usuario = new { user.Id, user.Nome, user.Email, perfil = user.Perfil.ToString() } });
    }
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        if (!long.TryParse(User.FindFirst("sub")?.Value, out var id)) return Unauthorized();
        var user = await db.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id && u.Ativo);
        if (user is null) return Unauthorized();
        return Ok(new { user.Id, user.Nome, user.Email, perfil = user.Perfil.ToString() });
    }
    [Authorize(Roles = "Administrador")]
    [HttpGet("admin")]
    public IActionResult Admin() => Ok(new { mensagem = "Acesso administrativo autorizado." });
}
