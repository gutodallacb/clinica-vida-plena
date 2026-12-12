using ClinicaVidaPlena.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaPlena.Infrastructure.Persistence;

public class ClinicaDbContext(DbContextOptions<ClinicaDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Unidade> Unidades => Set<Unidade>();
    public DbSet<Profissional> Profissionais => Set<Profissional>();
    public DbSet<Disponibilidade> Disponibilidades => Set<Disponibilidade>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
    public DbSet<Auditoria> Auditorias => Set<Auditoria>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<Usuario>(e => {
            e.ToTable("usuarios", t => t.HasCheckConstraint("ck_usuarios_perfil", "\"Perfil\" IN (1,2,3)"));
            e.Property(x => x.Nome).HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.Property(x => x.SenhaHash).HasMaxLength(255).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });
        model.Entity<Paciente>(e => {
            e.ToTable("pacientes", t => t.HasCheckConstraint("ck_pacientes_cpf", "\"Cpf\" ~ '^[0-9]{11}$'"));
            e.Property(x => x.Nome).HasMaxLength(150).IsRequired();
            e.Property(x => x.Cpf).HasMaxLength(11).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.Telefone).HasMaxLength(20);
            e.HasIndex(x => x.Cpf).IsUnique();
        });
        model.Entity<Unidade>(e => {
            e.ToTable("unidades");
            e.Property(x => x.Nome).HasMaxLength(150).IsRequired();
            e.Property(x => x.Endereco).HasMaxLength(255).IsRequired();
            e.Property(x => x.Telefone).HasMaxLength(20);
        });
        model.Entity<Profissional>(e => {
            e.ToTable("profissionais");
            e.Property(x => x.Nome).HasMaxLength(150).IsRequired();
            e.Property(x => x.Especialidade).HasMaxLength(100).IsRequired();
            e.Property(x => x.RegistroProfissional).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.RegistroProfissional).IsUnique();
            e.HasOne(x => x.Usuario).WithOne().HasForeignKey<Profissional>(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });
        model.Entity<Disponibilidade>(e => {
            e.ToTable("disponibilidades", t => {
                t.HasCheckConstraint("ck_disponibilidades_dia", "\"DiaSemana\" BETWEEN 0 AND 6");
                t.HasCheckConstraint("ck_disponibilidades_horario", "\"HoraFim\" > \"HoraInicio\"");
            });
            e.HasOne(x => x.Profissional).WithMany().HasForeignKey(x => x.ProfissionalId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Unidade).WithMany().HasForeignKey(x => x.UnidadeId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.ProfissionalId, x.DiaSemana });
        });
        model.Entity<Agendamento>(e => {
            e.ToTable("agendamentos", t => {
                t.HasCheckConstraint("ck_agendamentos_horario", "\"DataFim\" > \"DataInicio\"");
                t.HasCheckConstraint("ck_agendamentos_status", "\"Status\" BETWEEN 1 AND 6");
            });
            e.Property(x => x.Observacao).HasMaxLength(500);
            e.HasOne(x => x.Paciente).WithMany().HasForeignKey(x => x.PacienteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Profissional).WithMany().HasForeignKey(x => x.ProfissionalId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Unidade).WithMany().HasForeignKey(x => x.UnidadeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.DataInicio);
            e.HasIndex(x => x.Status);
        });
        model.Entity<Auditoria>(e => {
            e.ToTable("auditorias");
            e.Property(x => x.Tabela).HasMaxLength(100).IsRequired();
            e.Property(x => x.Acao).HasMaxLength(30).IsRequired();
            e.Property(x => x.Detalhes).HasColumnType("jsonb");
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.DataHora);
        });
    }
}
