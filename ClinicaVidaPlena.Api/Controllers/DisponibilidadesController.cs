using ClinicaVidaPlena.Domain.Entities;
using ClinicaVidaPlena.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaPlena.Api.Controllers;
[ApiController]
[Route("api/disponibilidades")]
[Authorize(Roles = "Administrador,Recepcionista")]
public class DisponibilidadesController(ClinicaDbContext db) : ControllerBase
{
    public record DisponibilidadeDto(long ProfissionalId, long UnidadeId, DayOfWeek DiaSemana, TimeOnly HoraInicio, TimeOnly HoraFim);
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await db.Disponibilidades.AsNoTracking().Select(x => new { x.Id, x.ProfissionalId, x.UnidadeId, x.DiaSemana, x.HoraInicio, x.HoraFim, x.Ativo }).ToListAsync());
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Criar(DisponibilidadeDto r)
    {
        if (!Enum.IsDefined(r.DiaSemana) || r.HoraFim <= r.HoraInicio) return BadRequest(new { mensagem = "O horário final deve ser posterior ao inicial. Confira também o dia da semana." });
        if (!await db.Profissionais.AnyAsync(x => x.Id == r.ProfissionalId && x.Ativo) || !await db.Unidades.AnyAsync(x => x.Id == r.UnidadeId && x.Ativo)) return BadRequest(new { mensagem = "Selecione um profissional e uma unidade ativos." });
        if (!long.TryParse(User.FindFirst("sub")?.Value, out var uid)) return Unauthorized();
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        try {
            if (await db.Disponibilidades.AnyAsync(x => x.Ativo && x.ProfissionalId == r.ProfissionalId && x.DiaSemana == r.DiaSemana && x.HoraInicio < r.HoraFim && x.HoraFim > r.HoraInicio)) return Conflict(new { mensagem = "O profissional já possui atendimento previsto nesse intervalo." });
            var item = new Disponibilidade { ProfissionalId = r.ProfissionalId, UnidadeId = r.UnidadeId, DiaSemana = r.DiaSemana, HoraInicio = r.HoraInicio, HoraFim = r.HoraFim };
            db.Disponibilidades.Add(item); await db.SaveChangesAsync();
            db.Auditorias.Add(new Auditoria { UsuarioId = uid, Tabela = "disponibilidades", RegistroId = item.Id, Acao = "INCLUSAO" });
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return StatusCode(201, new { item.Id });
        } catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException pg && pg.SqlState == "40001") { return Conflict(new { mensagem = "Outro usuário alterou esses dados. Atualize a página e tente novamente." }); }
        catch (Npgsql.PostgresException ex) when (ex.SqlState == "40001") { return Conflict(new { mensagem = "Outro usuário alterou esses dados. Atualize a página e tente novamente." }); }
    }
}
