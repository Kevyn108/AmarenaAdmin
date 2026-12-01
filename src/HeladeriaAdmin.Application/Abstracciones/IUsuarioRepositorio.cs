using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Abstracciones;

public interface IUsuarioRepositorio
{
    Task<UsuarioAuthDto?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken cancellationToken = default);
    Task ActualizarHashClaveAsync(Guid id, string hashClave, CancellationToken cancellationToken = default);
}
