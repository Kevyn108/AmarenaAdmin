namespace HeladeriaAdmin.Domain.Entidades;

public class CierreMes : EntidadAuditable
{
    public Guid Id { get; set; }
    public int Anio { get; set; }
    public int Mes { get; set; }
    public decimal TotalVentas { get; set; }
    public decimal TotalGastos { get; set; }
    public decimal ResultadoNeto { get; set; }
    public decimal ReservaSiguienteMes { get; set; }
    public DateTime FechaCierre { get; set; } = DateTime.UtcNow;
    public string Estado { get; set; } = EstadosCierreMes.Cerrado;

    public ICollection<LiquidacionCierre> Liquidaciones { get; set; } = new List<LiquidacionCierre>();
}

public static class EstadosCierreMes
{
    public const string Cerrado = "Cerrado";
    public const string Reabierto = "Reabierto";
}
