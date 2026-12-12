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
[Route("api/unidades")]
[Authorize]
public class UnidadesController(ClinicaDbContext db) : CadastroController(db)
{
    public record CadastroDto([Required, StringLength(150)] string Nome, [Required, StringLength(255)] string Endereco, [StringLength(20)] string? Telefone, bool Ativo = true);
    [HttpGet]
    [Authorize(Roles = "Administrador,Recepcionista,Profissional")]
    public async Task<IActionResult> Listar() => Ok(await Db.Unidades.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Nome, x.Endereco, x.Telefone, x.Ativo }).ToListAsync());
    [HttpGet("{id:long}")]
    [Authorize(Roles = "Administrador,Recepcionista,Profissional")]
    public async Task<IActionResult> Buscar(long id)
    {
        var item = await Db.Unidades.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.Id, x.Nome, x.Endereco, x.Telefone, x.Ativo }).SingleOrDefaultAsync();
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
        var x = id.HasValue ? await Db.Unidades.FindAsync(id.Value) : null;
        if (id.HasValue && x is null) return NotFound();
        
        bool novo = x is null;
        x ??= new Unidade();
        x.Nome = r.Nome.Trim(); x.Endereco = r.Endereco.Trim(); x.Telefone = r.Telefone; x.Ativo = r.Ativo;
        if (novo) Db.Unidades.Add(x);
        return await Salvar("unidades", x.Id, novo ? "INCLUSAO" : "ALTERACAO", () => x.Id, () => novo ? CreatedAtAction(nameof(Buscar), new { id = x.Id }, new { x.Id, x.Nome, x.Endereco, x.Telefone, x.Ativo }) : Ok(new { x.Id, x.Nome, x.Endereco, x.Telefone, x.Ativo }));
    }
    
}


