using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Abstracciones;

public interface IAutenticacionServicio
{
    Task<UsuarioSesionDto?> ValidarAsync(LoginSolicitudDto solicitud, CancellationToken cancellationToken = default);
}
