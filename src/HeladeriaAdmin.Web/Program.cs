using HeladeriaAdmin.Application;
using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Infrastructure;
using HeladeriaAdmin.Infrastructure.Persistencia;
using HeladeriaAdmin.Web.Components;
using HeladeriaAdmin.Web.Endpoints;
using Microsoft.AspNetCore.Authentication.Cookies;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "HeladeriaAdmin.Auth";
        options.LoginPath = "/login";
        options.LogoutPath = "/cuenta/logout";
        options.AccessDeniedPath = "/login";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

// Autorización por página ([Authorize] en _Imports). Sin FallbackPolicy para no bloquear CSS/JS.
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HeladeriaDbContext>();
    var hashClave = scope.ServiceProvider.GetRequiredService<IHashClaveServicio>();
    await HeladeriaDbSeeder.InicializarAsync(db, hashClave);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapCuentaEndpoints();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
