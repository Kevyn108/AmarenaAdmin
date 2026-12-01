namespace HeladeriaAdmin.Application.DTOs;

public sealed class GastoDto
{
    public Guid Id { get; init; }
    public DateOnly Fecha { get; init; }
    public Guid CategoriaGastoId { get; init; }
    public string CategoriaNombre { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public decimal Monto { get; init; }
    public string FormaPago { get; init; } = string.Empty;
    public DateTime FechaCreacion { get; init; }
    public bool Anulado { get; init; }
}

public sealed class GastoEscrituraDto
{
    public DateOnly Fecha { get; set; }
    public Guid CategoriaGastoId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string FormaPago { get; set; } = "Efectivo";
}
