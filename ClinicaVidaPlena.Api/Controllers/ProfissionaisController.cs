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
[Route("api/profissionais")]
[Authorize]
public class ProfissionaisController(ClinicaDbContext db) : CadastroController(db)
{
    public record CadastroDto([Required, StringLength(150)] string Nome, [Required, StringLength(100)] string Especialidade, [Required, StringLength(30)] string RegistroProfissional, long? UsuarioId, bool Ativo = true);
    [HttpGet]
    [Authorize(Roles = "Administrador,Recepcionista,Profissional")]
    public async Task<IActionResult> Listar() => Ok(await Db.Profissionais.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Nome, x.Especialidade, x.RegistroProfissional, x.UsuarioId, x.Ativo }).ToListAsync());
    [HttpGet("{id:long}")]
    [Authorize(Roles = "Administrador,Recepcionista,Profissional")]
    public async Task<IActionResult> Buscar(long id)
    {
        var item = await Db.Profissionais.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.Id, x.Nome, x.Especialidade, x.RegistroProfissional, x.UsuarioId, x.Ativo }).SingleOrDefaultAsync();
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
        var x = id.HasValue ? await Db.Profissionais.FindAsync(id.Value) : null;
        if (id.HasValue && x is null) return NotFound();
        if (r.UsuarioId.HasValue && !await Db.Usuarios.AnyAsync(u => u.Id == r.UsuarioId && u.Ativo && u.Perfil == PerfilUsuario.Profissional)) return BadRequest(new { mensagem = "Selecione um usuário com perfil de profissional." });
        bool novo = x is null;
        x ??= new Profissional();
        x.Nome = r.Nome.Trim(); x.Especialidade = r.Especialidade.Trim(); x.RegistroProfissional = r.RegistroProfissional.Trim().ToUpperInvariant(); x.UsuarioId = r.UsuarioId; x.Ativo = r.Ativo;
        if (novo) Db.Profissionais.Add(x);
        return await Salvar("profissionais", x.Id, novo ? "INCLUSAO" : "ALTERACAO", () => x.Id, () => novo ? CreatedAtAction(nameof(Buscar), new { id = x.Id }, new { x.Id, x.Nome, x.Especialidade, x.RegistroProfissional, x.UsuarioId, x.Ativo }) : Ok(new { x.Id, x.Nome, x.Especialidade, x.RegistroProfissional, x.UsuarioId, x.Ativo }));
    }
    
}


