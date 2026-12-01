# HeladeriaAdmin — constitución del proyecto

Versión 1.0.0

## Stack

- .NET 10 (`net10.0`)
- Blazor Server (InteractiveServer) + MudBlazor
- EF Core + SQL Server (LocalDB en desarrollo / Express en el PC de la heladería)
- Monolito modular (una sola solución desplegable)

## Capas

```text
HeladeriaAdmin.Web            UI Blazor + MudBlazor + host
HeladeriaAdmin.Application    casos de uso, abstracciones, DTOs
HeladeriaAdmin.Domain         entidades de negocio (español)
HeladeriaAdmin.Infrastructure EF Core, SQL Server, seed, backups
```

Dependencias: Web → Application + Infrastructure; Infrastructure → Application + Domain; Application → Domain.

No separar API/backend en otro host mientras el uso sea 1 PC local.

## Marca visual

- Morado: `#4A148C` / `#6A1B9A` (primario, app bar)
- Aguamarina: `#1ABC9C` / `#48C9B0` (secundario, acentos)

## Base de datos

Tablas y columnas en español: `Gastos`, `VentasDiarias`, `CategoriasGasto`, `Socios`, `CierresMes`, `LiquidacionesCierre`, `Usuarios`, `MovimientosColchon`.

## Despliegue local

App en el PC de la heladería + SQL Express/LocalDB + acceso por `localhost` (acceso directo del navegador). Backup diario obligatorio.
