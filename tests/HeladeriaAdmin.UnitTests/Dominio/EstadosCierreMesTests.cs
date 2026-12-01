using FluentAssertions;
using HeladeriaAdmin.Domain.Entidades;

namespace HeladeriaAdmin.UnitTests.Dominio;

public class EstadosCierreMesTests
{
    [Fact]
    public void Estados_deben_estar_definidos_en_espanol()
    {
        EstadosCierreMes.Cerrado.Should().Be("Cerrado");
        EstadosCierreMes.Reabierto.Should().Be("Reabierto");
    }
}
