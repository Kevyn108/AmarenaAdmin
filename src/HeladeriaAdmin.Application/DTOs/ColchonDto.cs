namespace HeladeriaAdmin.Application.DTOs;

public sealed class ColchonResumenDto
{
    public decimal Saldo { get; init; }
    public decimal TotalIngresos { get; init; }
    public decimal TotalRetiros { get; init; }
}

public sealed class MovimientoColchonDto
{
    public Guid Id { get; init; }
    public DateOnly Fecha { get; init; }
    public string TipoMovimiento { get; init; } = string.Empty;
    public decimal Monto { get; init; }
    public string Observacion { get; init; } = string.Empty;
    public DateTime FechaCreacion { get; init; }
}

public sealed class MovimientoColchonEscrituraDto
{
    public DateOnly Fecha { get; set; }
    public string TipoMovimiento { get; set; } = "Ingreso";
    public decimal Monto { get; set; }
    public string Observacion { get; set; } = string.Empty;
}
