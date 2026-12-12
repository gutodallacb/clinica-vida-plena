using System.ComponentModel.DataAnnotations;
using ClinicaVidaPlena.Domain.Entities;
using ClinicaVidaPlena.Domain.Enums;
using ClinicaVidaPlena.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
namespace ClinicaVidaPlena.Api.Controllers;
[ApiController]
[Route("api/agendamentos")]
[Authorize(Roles = "Administrador,Recepcionista,Profissional")]
public class AgendamentosController(ClinicaDbContext db) : ControllerBase
{
    private static readonly TimeZoneInfo Fuso = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
    public record AgendamentoDto(long PacienteId, long ProfissionalId, long UnidadeId, DateTimeOffset DataInicio, DateTimeOffset DataFim, [StringLength(500)] string? Observacao);
    public record StatusDto(StatusAgendamento Status);
    private long UsuarioId => long.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : 0;
    private IQueryable<Agendamento> Visiveis() => User.IsInRole("Profissional") ? db.Agendamentos.Where(x => x.Profissional.UsuarioId == UsuarioId) : db.Agendamentos;
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await Visiveis().AsNoTracking().OrderBy(x => x.DataInicio).Select(x => new { x.Id, x.PacienteId, Paciente = x.Paciente.Nome, x.ProfissionalId, Profissional = x.Profissional.Nome, x.UnidadeId, Unidade = x.Unidade.Nome, x.DataInicio, x.DataFim, x.Status }).ToListAsync());
    [HttpGet("horarios")]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Horarios(long profissionalId, long unidadeId, DateOnly data)
    {
        if (data == default || data.Year > 9998) return BadRequest();
        var inicioDia = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(data.ToDateTime(TimeOnly.MinValue), Fuso));
        var fimDia = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(data.AddDays(1).ToDateTime(TimeOnly.MinValue), Fuso));
        var janelas = await db.Disponibilidades.Where(x => x.Ativo && x.Profissional.Ativo && x.Unidade.Ativo && x.ProfissionalId == profissionalId && x.UnidadeId == unidadeId && x.DiaSemana == data.DayOfWeek).ToListAsync();
        var ocupados = await db.Agendamentos.Where(x => x.ProfissionalId == profissionalId && x.Status != StatusAgendamento.Cancelado && x.DataInicio < fimDia && x.DataFim > inicioDia).ToListAsync();
        var livres = new List<object>();
        foreach (var j in janelas) {
            for (var t = data.ToDateTime(j.HoraInicio); t.AddMinutes(30) <= data.ToDateTime(j.HoraFim); t = t.AddMinutes(30)) {
                var ini = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(t, Fuso)); var fim = ini.AddMinutes(30);
                if (ini > DateTimeOffset.UtcNow && !ocupados.Any(x => x.DataInicio < fim && x.DataFim > ini)) livres.Add(new { dataInicio = ini, dataFim = fim });
            }
        }
        return Ok(livres);
    }
    [HttpPost]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public Task<IActionResult> Criar(AgendamentoDto r) => Gravar(null, r);
    [HttpPut("{id:long}/reagendar")]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public Task<IActionResult> Reagendar(long id, AgendamentoDto r) => Gravar(id, r);
    private async Task<IActionResult> Gravar(long? id, AgendamentoDto r)
    {
        if (UsuarioId == 0) return Unauthorized();
        var inicio = r.DataInicio.ToUniversalTime(); var fim = r.DataFim.ToUniversalTime();
        if (inicio <= DateTimeOffset.UtcNow || fim - inicio != TimeSpan.FromMinutes(30)) return BadRequest(new { mensagem = "Selecione um horário futuro com duração de 30 minutos." });
        var localInicio = TimeZoneInfo.ConvertTime(inicio, Fuso); var localFim = TimeZoneInfo.ConvertTime(fim, Fuso);
        if (localInicio.Date != localFim.Date) return BadRequest();
        var hi = TimeOnly.FromDateTime(localInicio.DateTime); var hf = TimeOnly.FromDateTime(localFim.DateTime);
        var dia = localInicio.DayOfWeek;
        var janelas = await db.Disponibilidades.Where(x => x.Ativo && x.Profissional.Ativo && x.Unidade.Ativo && x.ProfissionalId == r.ProfissionalId && x.UnidadeId == r.UnidadeId && x.DiaSemana == dia && x.HoraInicio <= hi && x.HoraFim >= hf).ToListAsync();
        if (!janelas.Any(x => (hi.ToTimeSpan() - x.HoraInicio.ToTimeSpan()).Ticks % TimeSpan.FromMinutes(30).Ticks == 0) || !await db.Pacientes.AnyAsync(x => x.Id == r.PacienteId && x.Ativo)) return BadRequest(new { mensagem = "Confira a disponibilidade do profissional e a situação do paciente." });
        var item = id.HasValue ? await db.Agendamentos.FindAsync(id.Value) : new Agendamento();
        if (item is null) return NotFound();
        if (id.HasValue && item.Status is not (StatusAgendamento.Agendado or StatusAgendamento.Confirmado)) return Conflict(new { mensagem = "Não é possível reagendar uma consulta nessa situação." });
        item.PacienteId = r.PacienteId; item.ProfissionalId = r.ProfissionalId; item.UnidadeId = r.UnidadeId; item.DataInicio = inicio; item.DataFim = fim; item.Observacao = r.Observacao; item.Status = StatusAgendamento.Agendado; item.AtualizadoEm = DateTimeOffset.UtcNow;
        if (!id.HasValue) { item.UsuarioId = UsuarioId; db.Agendamentos.Add(item); }
        return await Salvar(item, id.HasValue ? "REAGENDAMENTO" : "AGENDAMENTO", id.HasValue ? 200 : 201);
    }
    [HttpPatch("{id:long}/status")]
    public async Task<IActionResult> AlterarStatus(long id, StatusDto r)
    {
        if (UsuarioId == 0) return Unauthorized();
        var item = await Visiveis().SingleOrDefaultAsync(x => x.Id == id); if (item is null) return NotFound();
        if (User.IsInRole("Profissional") && r.Status is not (StatusAgendamento.EmAtendimento or StatusAgendamento.Concluido or StatusAgendamento.Faltou)) return Forbid();
        bool permitido = item.Status switch {
            StatusAgendamento.Agendado => r.Status is StatusAgendamento.Confirmado or StatusAgendamento.Cancelado or StatusAgendamento.EmAtendimento or StatusAgendamento.Faltou,
            StatusAgendamento.Confirmado => r.Status is StatusAgendamento.Cancelado or StatusAgendamento.EmAtendimento or StatusAgendamento.Faltou,
            StatusAgendamento.EmAtendimento => r.Status == StatusAgendamento.Concluido,
            _ => false };
        if (!permitido) return Conflict(new { mensagem = "Essa mudança de situação não está disponível para a consulta." });
        if ((r.Status is StatusAgendamento.EmAtendimento or StatusAgendamento.Faltou) && item.DataInicio > DateTimeOffset.UtcNow) return BadRequest(new { mensagem = "A consulta ainda não começou." });
        item.Status = r.Status; item.AtualizadoEm = DateTimeOffset.UtcNow;
        return await Salvar(item, "STATUS_" + r.Status.ToString().ToUpperInvariant(), 200);
    }
    private async Task<IActionResult> Salvar(Agendamento item, string acao, int codigo)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        try {
            await db.SaveChangesAsync(); db.Auditorias.Add(new Auditoria { UsuarioId = UsuarioId, Tabela = "agendamentos", RegistroId = item.Id, Acao = acao }); await db.SaveChangesAsync(); await tx.CommitAsync();
            return StatusCode(codigo, new { item.Id, item.Status, item.DataInicio, item.DataFim });
        } catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg && pg.SqlState == "23P01") { await tx.RollbackAsync(); return Conflict(new { mensagem = "Esse horário já está ocupado pelo profissional ou pelo paciente. Escolha outro horário." }); }
    }
}
