namespace HeladeriaAdmin.Application.DTOs;

public sealed class UsuarioSesionDto
{
    public Guid Id { get; init; }
    public string NombreUsuario { get; init; } = string.Empty;
}

public sealed class UsuarioAuthDto
{
    public Guid Id { get; init; }
    public string NombreUsuario { get; init; } = string.Empty;
    public string HashClave { get; init; } = string.Empty;
    public bool Activo { get; init; }
}
