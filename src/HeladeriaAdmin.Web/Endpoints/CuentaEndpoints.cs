using System.Security.Claims;
using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace HeladeriaAdmin.Web.Endpoints;

public static class CuentaEndpoints
{
    public static IEndpointRouteBuilder MapCuentaEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var grupo = endpoints.MapGroup("/cuenta").AllowAnonymous().DisableAntiforgery();

        grupo.MapPost("/login", async (
            HttpContext http,
            [FromForm] string nombreUsuario,
            [FromForm] string clave,
            IAutenticacionServicio autenticacion) =>
        {
            var sesion = await autenticacion.ValidarAsync(new LoginSolicitudDto
            {
                NombreUsuario = nombreUsuario,
                Clave = clave
            });

            if (sesion is null)
            {
                return Results.Redirect("/login?error=1");
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, sesion.Id.ToString()),
                new(ClaimTypes.Name, sesion.NombreUsuario)
            };

            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identidad);

            await http.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                });

            return Results.Redirect("/");
        });

        grupo.MapPost("/logout", async (HttpContext http) =>
        {
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Redirect("/login");
        });

        return endpoints;
    }
}
