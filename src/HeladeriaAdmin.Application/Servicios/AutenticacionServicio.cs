using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Servicios;

public sealed class AutenticacionServicio : IAutenticacionServicio
{
    private readonly IUsuarioRepositorio _usuarios;
    private readonly IHashClaveServicio _hashClave;

    public AutenticacionServicio(IUsuarioRepositorio usuarios, IHashClaveServicio hashClave)
    {
        _usuarios = usuarios;
        _hashClave = hashClave;
    }

    public async Task<UsuarioSesionDto?> ValidarAsync(LoginSolicitudDto solicitud, CancellationToken cancellationToken = default)
    {
        var nombre = solicitud.NombreUsuario?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrEmpty(solicitud.Clave))
        {
            return null;
        }

        var usuario = await _usuarios.ObtenerPorNombreAsync(nombre, cancellationToken);
        if (usuario is null || !usuario.Activo)
        {
            return null;
        }

        if (!_hashClave.Verificar(solicitud.Clave, usuario.HashClave))
        {
            return null;
        }

        return new UsuarioSesionDto
        {
            Id = usuario.Id,
            NombreUsuario = usuario.NombreUsuario
        };
    }
}
