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
[Route("api/pacientes")]
[Authorize]
public class PacientesController(ClinicaDbContext db) : CadastroController(db)
{
    public record CadastroDto([Required, StringLength(150)] string Nome, [Required, RegularExpression(@"^[0-9]{11}$")] string Cpf, DateOnly DataNascimento, [StringLength(20)] string? Telefone, [EmailAddress, StringLength(150)] string? Email, bool Ativo = true);
    [HttpGet]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Listar() => Ok(await Db.Pacientes.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Nome, x.Cpf, x.DataNascimento, x.Telefone, x.Email, x.Ativo }).ToListAsync());
    [HttpGet("{id:long}")]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Buscar(long id)
    {
        var item = await Db.Pacientes.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.Id, x.Nome, x.Cpf, x.DataNascimento, x.Telefone, x.Email, x.Ativo }).SingleOrDefaultAsync();
        return item is null ? NotFound() : Ok(item);
    }
    [HttpPost]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public Task<IActionResult> Criar(CadastroDto r) => Gravar(null, r);
    [HttpPut("{id:long}")]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public Task<IActionResult> Atualizar(long id, CadastroDto r) => Gravar(id, r);
    private async Task<IActionResult> Gravar(long? id, CadastroDto r)
    {
        var x = id.HasValue ? await Db.Pacientes.FindAsync(id.Value) : null;
        if (id.HasValue && x is null) return NotFound();
        if (r.DataNascimento == default || r.DataNascimento > DateOnly.FromDateTime(DateTime.Today) || !CpfValido(r.Cpf)) return BadRequest(new { mensagem = "Confira o CPF e a data de nascimento informados." });
        bool novo = x is null;
        x ??= new Paciente();
        x.Nome = r.Nome.Trim(); x.Cpf = r.Cpf; x.DataNascimento = r.DataNascimento; x.Telefone = r.Telefone; x.Email = r.Email; x.Ativo = r.Ativo;
        if (novo) Db.Pacientes.Add(x);
        return await Salvar("pacientes", x.Id, novo ? "INCLUSAO" : "ALTERACAO", () => x.Id, () => novo ? CreatedAtAction(nameof(Buscar), new { id = x.Id }, new { x.Id, x.Nome, x.Cpf, x.DataNascimento, x.Telefone, x.Email, x.Ativo }) : Ok(new { x.Id, x.Nome, x.Cpf, x.DataNascimento, x.Telefone, x.Email, x.Ativo }));
    }
    private static bool CpfValido(string s) { if (s.Length != 11 || s.Any(c => c < '0' || c > '9') || s.Distinct().Count() == 1) return false; for (int n = 9; n <= 10; n++) { int soma = 0; for (int i = 0; i < n; i++) soma += (s[i]-'0') * (n+1-i); int d = (soma*10)%11; if ((d == 10 ? 0 : d) != s[n]-'0') return false; } return true; }
}


