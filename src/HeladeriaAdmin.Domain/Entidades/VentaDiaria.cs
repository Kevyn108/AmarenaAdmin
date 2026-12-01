namespace HeladeriaAdmin.Domain.Entidades;

public class VentaDiaria : EntidadAuditable
{
    public Guid Id { get; set; }
    public DateOnly Fecha { get; set; }
    public decimal MontoEfectivo { get; set; }
    public decimal MontoTransferencia { get; set; }
    public decimal Monto { get; set; }
    public string? Nota { get; set; }
}
