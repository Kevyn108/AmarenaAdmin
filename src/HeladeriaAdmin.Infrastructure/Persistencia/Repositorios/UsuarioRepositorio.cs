using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HeladeriaAdmin.Infrastructure.Persistencia.Repositorios;

public sealed class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly HeladeriaDbContext _db;

    public UsuarioRepositorio(HeladeriaDbContext db)
    {
        _db = db;
    }

    public async Task<UsuarioAuthDto?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken cancellationToken = default)
    {
        return await _db.Usuarios
            .AsNoTracking()
            .Where(u => u.NombreUsuario == nombreUsuario)
            .Select(u => new UsuarioAuthDto
            {
                Id = u.Id,
                NombreUsuario = u.NombreUsuario,
                HashClave = u.HashClave,
                Activo = u.Activo
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task ActualizarHashClaveAsync(Guid id, string hashClave, CancellationToken cancellationToken = default)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (usuario is null)
        {
            return;
        }

        usuario.HashClave = hashClave;
        usuario.FechaActualizacion = DateTime.UtcNow;
        usuario.UsuarioModificacion = "sistema";
        await _db.SaveChangesAsync(cancellationToken);
    }
}
