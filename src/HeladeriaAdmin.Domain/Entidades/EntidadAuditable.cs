namespace HeladeriaAdmin.Domain.Entidades;

public abstract class EntidadAuditable
{
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public string UsuarioCreacion { get; set; } = string.Empty;
    public DateTime? FechaActualizacion { get; set; }
    public string? UsuarioModificacion { get; set; }
}
