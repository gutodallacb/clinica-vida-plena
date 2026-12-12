using System.ComponentModel.DataAnnotations;
using ClinicaVidaPlena.Domain.Entities;
using ClinicaVidaPlena.Domain.Enums;
using ClinicaVidaPlena.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
namespace ClinicaVidaPlena.Api.Controllers;
[ApiController]
[Route("api/usuarios")]
[Authorize]
public class UsuariosController(ClinicaDbContext db, IPasswordHasher<Usuario> hasher) : CadastroController(db)
{
    public record CadastroDto([Required, StringLength(150)] string Nome, [Required, EmailAddress, StringLength(150)] string Email, PerfilUsuario Perfil, [StringLength(256, MinimumLength = 12)] string? Senha, bool Ativo = true);
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Listar() => Ok(await Db.Usuarios.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Nome, x.Email, x.Perfil, x.Ativo }).ToListAsync());
    [HttpGet("{id:long}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Buscar(long id)
    {
        var item = await Db.Usuarios.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.Id, x.Nome, x.Email, x.Perfil, x.Ativo }).SingleOrDefaultAsync();
        return item is null ? NotFound() : Ok(item);
    }
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public Task<IActionResult> Criar(CadastroDto r) => Gravar(null, r);
    [HttpPut("{id:long}")]
    [Authorize(Roles = "Administrador")]
    public Task<IActionResult> Atualizar(long id, CadastroDto r) => Gravar(id, r);
    private async Task<IActionResult> Gravar(long? id, CadastroDto r)
    {
        var x = id.HasValue ? await Db.Usuarios.FindAsync(id.Value) : null;
        if (id.HasValue && x is null) return NotFound();
        if (!Enum.IsDefined(r.Perfil)) return BadRequest(new { mensagem = "Selecione um perfil de acesso válido." }); if (x is null && string.IsNullOrWhiteSpace(r.Senha)) return BadRequest(new { mensagem = "Informe uma senha para o usuário." }); if (x is not null && (x.Perfil != r.Perfil || x.Ativo != r.Ativo)) return BadRequest(new { mensagem = "Neste momento, não é possível alterar o perfil ou a situação de um usuário existente." });
        bool novo = x is null;
        x ??= new Usuario();
        x.Nome = r.Nome.Trim(); x.Email = r.Email.Trim().ToLowerInvariant(); x.Perfil = r.Perfil; x.Ativo = r.Ativo; if (r.Senha is not null) x.SenhaHash = hasher.HashPassword(x, r.Senha);
        if (novo) Db.Usuarios.Add(x);
        return await Salvar("usuarios", x.Id, novo ? "INCLUSAO" : "ALTERACAO", () => x.Id, () => novo ? CreatedAtAction(nameof(Buscar), new { id = x.Id }, new { x.Id, x.Nome, x.Email, x.Perfil, x.Ativo }) : Ok(new { x.Id, x.Nome, x.Email, x.Perfil, x.Ativo }));
    }
    
}


