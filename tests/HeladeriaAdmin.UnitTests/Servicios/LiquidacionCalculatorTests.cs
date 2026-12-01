using FluentAssertions;
using HeladeriaAdmin.Application.Servicios;

namespace HeladeriaAdmin.UnitTests.Servicios;

public class LiquidacionCalculatorTests
{
    [Theory]
    [InlineData(1_000_000, 50, 500_000)]
    [InlineData(1_000_000, 30, 300_000)]
    [InlineData(333_333, 50, 166_666.5)]
    public void CalcularMonto_debe_respetar_porcentaje_y_redondeo(decimal neto, decimal porcentaje, decimal esperado)
    {
        LiquidacionCalculator.CalcularMonto(neto, porcentaje).Should().Be(esperado);
    }
}
