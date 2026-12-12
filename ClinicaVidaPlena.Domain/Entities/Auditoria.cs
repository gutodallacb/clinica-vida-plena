namespace ClinicaVidaPlena.Domain.Entities;

public class Auditoria
{
    public long Id { get; set; }
    public long UsuarioId { get; set; }
    public string Tabela { get; set; } = string.Empty;
    public long? RegistroId { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string? Detalhes { get; set; }
    public DateTimeOffset DataHora { get; set; } = DateTimeOffset.UtcNow;

    public Usuario Usuario { get; set; } = null!;
}
