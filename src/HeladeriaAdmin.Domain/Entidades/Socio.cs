namespace HeladeriaAdmin.Domain.Entidades;

public class Socio : EntidadAuditable
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal PorcentajeParticipacion { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<LiquidacionCierre> Liquidaciones { get; set; } = new List<LiquidacionCierre>();
}
