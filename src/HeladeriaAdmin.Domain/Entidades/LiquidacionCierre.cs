namespace HeladeriaAdmin.Domain.Entidades;

public class LiquidacionCierre : EntidadAuditable
{
    public Guid Id { get; set; }
    public Guid CierreMesId { get; set; }
    public Guid SocioId { get; set; }
    public decimal Monto { get; set; }

    public CierreMes CierreMes { get; set; } = null!;
    public Socio Socio { get; set; } = null!;
}
