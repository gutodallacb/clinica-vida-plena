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
public abstract class CadastroController(ClinicaDbContext db) : ControllerBase
{
    protected ClinicaDbContext Db => db;
    protected async Task<IActionResult> Salvar(string tabela, long id, string acao, Func<long> obterId, Func<IActionResult> resposta)
    {
        if (!long.TryParse(User.FindFirst("sub")?.Value, out var usuarioId)) return Unauthorized();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            await db.SaveChangesAsync();
            db.Auditorias.Add(new Auditoria { UsuarioId = usuarioId, Tabela = tabela, RegistroId = obterId(), Acao = acao });
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return resposta();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg && pg.SqlState == "23505")
        {
            await tx.RollbackAsync();
            return Conflict(new { mensagem = "Já existe um cadastro com esses dados." });
        }
    }
}


