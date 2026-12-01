namespace HeladeriaAdmin.Domain.Entidades;

public class MovimientoColchon : EntidadAuditable
{
    public Guid Id { get; set; }
    public DateOnly Fecha { get; set; }
    public string TipoMovimiento { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string Observacion { get; set; } = string.Empty;
}
