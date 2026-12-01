namespace HeladeriaAdmin.Domain.Entidades;

public class Usuario : EntidadAuditable
{
    public Guid Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string HashClave { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
