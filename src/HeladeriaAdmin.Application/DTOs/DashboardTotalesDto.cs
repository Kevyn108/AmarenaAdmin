namespace HeladeriaAdmin.Application.DTOs;

public sealed class DashboardTotalesDto
{
    public decimal GastosDia { get; init; }
    public decimal VentasDia { get; init; }
    public decimal UtilidadDia { get; init; }
    public decimal GastosMes { get; init; }
    public decimal VentasMes { get; init; }
    public decimal GastosEfectivoMes { get; init; }
    public decimal GastosTransferenciaMes { get; init; }
    public decimal VentasEfectivoMes { get; init; }
    public decimal VentasTransferenciaMes { get; init; }
    public decimal ResultadoNetoMes { get; init; }
    public decimal MargenMesPorcentaje { get; init; }
    public decimal PromedioVentaDiaria { get; init; }
    public int DiasConVenta { get; init; }
    public int DiasConGasto { get; init; }
    public int DiaDelMes { get; init; }
    public int DiasDelMes { get; init; }
    public decimal SaldoColchon { get; init; }
}

public sealed class DashboardDiaDto
{
    public DateOnly Fecha { get; init; }
    public decimal Ventas { get; init; }
    public decimal Gastos { get; init; }
    public decimal Utilidad { get; init; }
}

public sealed class DashboardCompletoDto
{
    public DashboardTotalesDto Totales { get; init; } = new();
    public IReadOnlyList<DashboardDiaDto> SerieDiaria { get; init; } = [];
}
