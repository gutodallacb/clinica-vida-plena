namespace ClinicaVidaPlena.Domain.Entities;

public class Profissional
{
    public long Id { get; set; }
    public long? UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Especialidade { get; set; } = string.Empty;
    public string RegistroProfissional { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public DateTimeOffset CriadoEm { get; set; } = DateTimeOffset.UtcNow;

    public Usuario? Usuario { get; set; }
}
