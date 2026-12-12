using ClinicaVidaPlena.Domain.Enums;
using ClinicaVidaPlena.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaPlena.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "Administrador")]
public class DashboardController(ClinicaDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Consultar(DateOnly? data)
    {
        var fuso = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        var dia = data ?? DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, fuso).DateTime);
        if (dia.Year < 2 || dia.Year > 9998) return BadRequest();
        var inicio = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(dia.ToDateTime(TimeOnly.MinValue), fuso));
        var fim = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(dia.AddDays(1).ToDateTime(TimeOnly.MinValue), fuso));
        var consultas = await db.Agendamentos.AsNoTracking().Where(x => x.DataInicio >= inicio && x.DataInicio < fim)
            .Select(x => new { x.Status, x.DataInicio, x.DataFim, x.UnidadeId, Unidade = x.Unidade.Nome }).ToListAsync();
        var janelas = await db.Disponibilidades.AsNoTracking().Where(x => x.Ativo && x.Profissional.Ativo && x.Unidade.Ativo && x.DiaSemana == dia.DayOfWeek)
            .Select(x => new { x.HoraInicio, x.HoraFim }).ToListAsync();
        var capacidade = janelas.Sum(x => (int)((x.HoraFim - x.HoraInicio).TotalMinutes / 30));
        var ocupadas = consultas.Count(x => x.Status != StatusAgendamento.Cancelado);
        return Ok(new {
            data = dia, totalConsultas = consultas.Count,
            agendadas = consultas.Count(x => x.Status == StatusAgendamento.Agendado),
            confirmadas = consultas.Count(x => x.Status == StatusAgendamento.Confirmado),
            emAtendimento = consultas.Count(x => x.Status == StatusAgendamento.EmAtendimento),
            concluidas = consultas.Count(x => x.Status == StatusAgendamento.Concluido),
            canceladas = consultas.Count(x => x.Status == StatusAgendamento.Cancelado),
            faltas = consultas.Count(x => x.Status == StatusAgendamento.Faltou),
            capacidade, ocupadas,
            ocupacaoPercentual = capacidade == 0 ? (double?)null : Math.Round(100.0 * ocupadas / capacidade, 1),
            pacientesAtivos = await db.Pacientes.CountAsync(x => x.Ativo),
            profissionaisAtivos = await db.Profissionais.CountAsync(x => x.Ativo),
            porUnidade = consultas.GroupBy(x => new { x.UnidadeId, x.Unidade }).Select(g => new { g.Key.UnidadeId, g.Key.Unidade, total = g.Count() })
        });
    }
}
