# HeladeriaAdmin

Aplicación administrativa local para control de **gastos**, **ventas Z** y **cierre de mes** de una heladería.

## Stack

- Blazor Server (.NET 10) + MudBlazor
- EF Core + SQL Server LocalDB / Express
- Monolito modular: `Web` / `Application` / `Domain` / `Infrastructure`

## Marca

Morado + aguamarina (tema MudBlazor en `HeladeriaAdmin.Web/Theme`).

## Requisitos

- SDK .NET 10
- SQL Server LocalDB o SQL Server Express

## Ejecutar en desarrollo

```powershell
cd C:\Amarena_Proj\HeladeriaAdmin
dotnet ef database update --project src/HeladeriaAdmin.Infrastructure --startup-project src/HeladeriaAdmin.Web
dotnet run --project src/HeladeriaAdmin.Web
```

Abrir la URL de `launchSettings` (HTTPS/HTTP local).

## Estructura

```text
src/
  HeladeriaAdmin.Web/
  HeladeriaAdmin.Application/
  HeladeriaAdmin.Domain/
  HeladeriaAdmin.Infrastructure/
tests/
  HeladeriaAdmin.UnitTests/
```
