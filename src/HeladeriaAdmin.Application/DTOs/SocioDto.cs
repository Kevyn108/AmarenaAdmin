namespace HeladeriaAdmin.Application.DTOs;

public sealed class SocioDto
{
    public Guid Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public decimal PorcentajeParticipacion { get; init; }
    public bool Activo { get; init; }
}

public sealed class SocioEscrituraDto
{
    public string Nombre { get; set; } = string.Empty;
    public decimal PorcentajeParticipacion { get; set; }
    public bool Activo { get; set; } = true;
}
