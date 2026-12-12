namespace ClinicaVidaPlena.Domain.Entities;

public class Disponibilidade
{
    public long Id { get; set; }
    public long ProfissionalId { get; set; }
    public long UnidadeId { get; set; }
    public DayOfWeek DiaSemana { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFim { get; set; }
    public bool Ativo { get; set; } = true;

    public Profissional Profissional { get; set; } = null!;
    public Unidade Unidade { get; set; } = null!;
}
