using System.Security.Claims;
using HeladeriaAdmin.Application.Abstracciones;
using Microsoft.AspNetCore.Http;

namespace HeladeriaAdmin.Infrastructure.Seguridad;

public sealed class UsuarioActualHttp : IUsuarioActual
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuarioActualHttp(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Usuario => _httpContextAccessor.HttpContext?.User;

    public bool EstaAutenticado => Usuario?.Identity?.IsAuthenticated == true;

    public Guid? Id
    {
        get
        {
            var valor = Usuario?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(valor, out var id) ? id : null;
        }
    }

    public string NombreUsuario =>
        Usuario?.Identity?.Name
        ?? Usuario?.FindFirstValue(ClaimTypes.Name)
        ?? string.Empty;
}
