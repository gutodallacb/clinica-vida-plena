using ClinicaVidaPlena.Domain.Enums;

namespace ClinicaVidaPlena.Domain.Entities;

public class Agendamento
{
    public long Id { get; set; }
    public long PacienteId { get; set; }
    public long ProfissionalId { get; set; }
    public long UnidadeId { get; set; }
    public long UsuarioId { get; set; }

    public DateTimeOffset DataInicio { get; set; }
    public DateTimeOffset DataFim { get; set; }

    public StatusAgendamento Status { get; set; } =
        StatusAgendamento.Agendado;

    public string? Observacao { get; set; }

    public DateTimeOffset CriadoEm { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset AtualizadoEm { get; set; } = DateTimeOffset.UtcNow;

    public Paciente Paciente { get; set; } = null!;
    public Profissional Profissional { get; set; } = null!;
    public Unidade Unidade { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
}
