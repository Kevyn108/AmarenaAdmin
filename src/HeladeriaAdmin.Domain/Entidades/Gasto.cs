namespace HeladeriaAdmin.Domain.Entidades;

public class Gasto : EntidadAuditable
{
    public Guid Id { get; set; }
    public DateOnly Fecha { get; set; }
    public Guid CategoriaGastoId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string FormaPago { get; set; } = "Efectivo";
    public bool Anulado { get; set; }

    public CategoriaGasto CategoriaGasto { get; set; } = null!;
}
