namespace HeladeriaAdmin.Application.DTOs;

public sealed class VentaDiariaDto
{
    public Guid Id { get; init; }
    public DateOnly Fecha { get; init; }
    public decimal MontoEfectivo { get; init; }
    public decimal MontoTransferencia { get; init; }
    public decimal Monto { get; init; }
    public string? Nota { get; init; }
    public DateTime FechaCreacion { get; init; }
}

public sealed class VentaDiariaEscrituraDto
{
    public DateOnly Fecha { get; set; }
    public decimal MontoEfectivo { get; set; }
    public decimal MontoTransferencia { get; set; }
    public string? Nota { get; set; }

    public decimal Monto => MontoEfectivo + MontoTransferencia;
}
