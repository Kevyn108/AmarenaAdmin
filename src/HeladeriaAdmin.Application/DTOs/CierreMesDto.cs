namespace HeladeriaAdmin.Application.DTOs;

public sealed class CierreMesDto
{
    public Guid Id { get; init; }
    public int Anio { get; init; }
    public int Mes { get; init; }
    public decimal TotalVentas { get; init; }
    public decimal TotalGastos { get; init; }
    public decimal ResultadoNeto { get; init; }
    public decimal ReservaSiguienteMes { get; init; }
    public decimal TotalALiquidar => ResultadoNeto - ReservaSiguienteMes;
    public DateTime FechaCierre { get; init; }
    public string Estado { get; init; } = string.Empty;
    public IReadOnlyList<LiquidacionCierreDto> Liquidaciones { get; init; } = [];
}

public sealed class LiquidacionCierreDto
{
    public Guid Id { get; init; }
    public Guid CierreMesId { get; init; }
    public Guid SocioId { get; init; }
    public string SocioNombre { get; init; } = string.Empty;
    public decimal PorcentajeParticipacion { get; init; }
    public decimal Monto { get; init; }
}

public sealed class CierreVistaPreviaDto
{
    public int Anio { get; init; }
    public int Mes { get; init; }
    public decimal TotalVentas { get; init; }
    public decimal TotalGastos { get; init; }
    public decimal ResultadoNeto { get; init; }
    public decimal ReservaSiguienteMes { get; init; }
    public decimal TotalALiquidar { get; init; }
    public decimal SumaPorcentajesActivos { get; init; }
    public IReadOnlyList<LiquidacionCierreDto> Liquidaciones { get; init; } = [];
}

public sealed class TotalesPeriodoDto
{
    public decimal TotalVentas { get; init; }
    public decimal TotalGastos { get; init; }
    public decimal ResultadoNeto { get; init; }
}

public sealed class LiquidacionEscrituraDto
{
    public Guid SocioId { get; init; }
    public decimal Monto { get; init; }
}

public sealed class CierreMesEscrituraDto
{
    public int Anio { get; init; }
    public int Mes { get; init; }
    public decimal TotalVentas { get; init; }
    public decimal TotalGastos { get; init; }
    public decimal ResultadoNeto { get; init; }
    public decimal ReservaSiguienteMes { get; init; }
    public string Estado { get; init; } = string.Empty;
    public IReadOnlyList<LiquidacionEscrituraDto> Liquidaciones { get; init; } = [];
}
