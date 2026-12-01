using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace HeladeriaAdmin.Infrastructure.Persistencia;

public static class HeladeriaDbSeeder
{
    public const string UsuarioAdmin = "admin";
    public const string ClaveAdminInicial = "admin123";
    public const string UsuarioIriana = "iriana";
    public const string ClaveIrianaInicial = "iriana123";
    public const string UsuarioSandra = "sandra";
    public const string ClaveSandraInicial = "sandra123";

    public static async Task InicializarAsync(HeladeriaDbContext context,IHashClaveServicio hashClave, CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);
        await SqlScriptInstaller.InstalarAsync(context, cancellationToken);

        await context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_Seed_DatosIniciales",
            cancellationToken);

        await NormalizarSociosAsync(context, cancellationToken);
        await AsegurarUsuariosInicialesAsync(context, hashClave, cancellationToken);
    }

    private static async Task NormalizarSociosAsync(
        HeladeriaDbContext context,
        CancellationToken cancellationToken)
    {
        var socios = await context.Socios
            .OrderBy(s => s.FechaCreacion)
            .ThenBy(s => s.Nombre)
            .ToListAsync(cancellationToken);

        if (socios.Count == 0)
        {
            return;
        }

        RenombrarSiPlaceholder(socios.ElementAtOrDefault(0), "Socio 1", "Iriana");
        RenombrarSiPlaceholder(socios.ElementAtOrDefault(1), "Socio 2", "Sandra");

        await context.SaveChangesAsync(cancellationToken);
    }

    private static void RenombrarSiPlaceholder(Socio? socio, string placeholder, string nombreReal)
    {
        if (socio is null)
        {
            return;
        }

        if (!string.Equals(socio.Nombre, placeholder, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        socio.Nombre = nombreReal;
        socio.FechaActualizacion = DateTime.UtcNow;
        socio.UsuarioModificacion = "sistema";
    }

    private static async Task AsegurarUsuariosInicialesAsync(
        HeladeriaDbContext context,
        IHashClaveServicio hashClave,
        CancellationToken cancellationToken)
    {
        await AsegurarUsuarioAsync(context, hashClave, UsuarioAdmin, ClaveAdminInicial, cancellationToken);
        await AsegurarUsuarioAsync(context, hashClave, UsuarioIriana, ClaveIrianaInicial, cancellationToken);
        await AsegurarUsuarioAsync(context, hashClave, UsuarioSandra, ClaveSandraInicial, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task AsegurarUsuarioAsync(
        HeladeriaDbContext context,
        IHashClaveServicio hashClave,
        string nombreUsuario,
        string claveInicial,
        CancellationToken cancellationToken)
    {
        var usuario = await context.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, cancellationToken);

        if (usuario is null)
        {
            context.Usuarios.Add(new Usuario
            {
                Id = Guid.NewGuid(),
                NombreUsuario = nombreUsuario,
                HashClave = hashClave.GenerarHash(claveInicial),
                Activo = true,
                FechaCreacion = DateTime.UtcNow,
                UsuarioCreacion = "sistema"
            });
            return;
        }

        if (string.Equals(usuario.HashClave, "CAMBIAR", StringComparison.Ordinal))
        {
            usuario.HashClave = hashClave.GenerarHash(claveInicial);
            usuario.FechaActualizacion = DateTime.UtcNow;
            usuario.UsuarioModificacion = "sistema";
        }
    }
}
