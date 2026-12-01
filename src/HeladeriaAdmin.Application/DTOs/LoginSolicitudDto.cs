namespace HeladeriaAdmin.Application.DTOs;

public sealed class LoginSolicitudDto
{
    public string NombreUsuario { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
}
