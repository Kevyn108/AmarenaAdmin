using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;
using HeladeriaAdmin.Domain.Constantes;

namespace HeladeriaAdmin.Application.Servicios;

public interface IGastoServicio
{
    Task<IReadOnlyList<GastoDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, bool incluirAnulados = false, CancellationToken cancellationToken = default);
    Task<Guid> CrearAsync(GastoEscrituraDto dto, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Guid id, GastoEscrituraDto dto, CancellationToken cancellationToken = default);
    Task AnularAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class GastoServicio : IGastoServicio
{
    private readonly IGastoRepositorio _repositorio;
    private readonly ICategoriaGastoRepositorio _categorias;
    private readonly ICierreMesRepositorio _cierres;
    private readonly IUsuarioActual _usuarioActual;

    public GastoServicio(
        IGastoRepositorio repositorio,
        ICategoriaGastoRepositorio categorias,
        ICierreMesRepositorio cierres,
        IUsuarioActual usuarioActual)
    {
        _repositorio = repositorio;
        _categorias = categorias;
        _cierres = cierres;
        _usuarioActual = usuarioActual;
    }

    public Task<IReadOnlyList<GastoDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, bool incluirAnulados = false, CancellationToken cancellationToken = default)
        => _repositorio.ListarAsync(desde, hasta, incluirAnulados, cancellationToken);

    public async Task<Guid> CrearAsync(GastoEscrituraDto dto, CancellationToken cancellationToken = default)
    {
        await ValidarEscrituraAsync(dto, cancellationToken);
        await PeriodoCerradoGuard.AsegurarAbiertoAsync(_cierres, dto.Fecha, cancellationToken);
        return await _repositorio.InsertarAsync(dto, _usuarioActual.NombreUsuario, cancellationToken);
    }

    public async Task ActualizarAsync(Guid id, GastoEscrituraDto dto, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            throw new NegocioException("Identificador de gasto inválido.");
        }

        var existente = await _repositorio.ObtenerAsync(id, cancellationToken)
            ?? throw new NegocioException("El gasto no existe.");

        if (existente.Anulado)
        {
            throw new NegocioException("No se puede editar un gasto anulado.");
        }

        await ValidarEscrituraAsync(dto, cancellationToken);
        await PeriodoCerradoGuard.AsegurarAbiertoAsync(_cierres, existente.Fecha, cancellationToken);
        await PeriodoCerradoGuard.AsegurarAbiertoAsync(_cierres, dto.Fecha, cancellationToken);
        await _repositorio.ActualizarAsync(id, dto, _usuarioActual.NombreUsuario, cancellationToken);
    }

    public async Task AnularAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            throw new NegocioException("Identificador de gasto inválido.");
        }

        var existente = await _repositorio.ObtenerAsync(id, cancellationToken)
            ?? throw new NegocioException("El gasto no existe.");

        if (existente.Anulado)
        {
            throw new NegocioException("El gasto ya está anulado.");
        }

        await PeriodoCerradoGuard.AsegurarAbiertoAsync(_cierres, existente.Fecha, cancellationToken);
        await _repositorio.AnularAsync(id, _usuarioActual.NombreUsuario, cancellationToken);
    }

    private async Task ValidarEscrituraAsync(GastoEscrituraDto dto, CancellationToken cancellationToken)
    {
        if (dto.Monto <= 0)
        {
            throw new NegocioException("El monto del gasto debe ser mayor a cero.");
        }

        if (dto.CategoriaGastoId == Guid.Empty)
        {
            throw new NegocioException("Debe seleccionar una categoría.");
        }

        if (!FormasPago.EsValida(dto.FormaPago))
        {
            throw new NegocioException("La forma de pago debe ser Efectivo o Transferencia.");
        }

        dto.FormaPago = FormasPago.Normalizar(dto.FormaPago);
        dto.Descripcion = string.IsNullOrWhiteSpace(dto.Descripcion) ? string.Empty : dto.Descripcion.Trim();

        var categorias = await _categorias.ListarAsync(soloActivas: true, cancellationToken);
        if (categorias.All(c => c.Id != dto.CategoriaGastoId))
        {
            throw new NegocioException("La categoría no existe o está inactiva.");
        }
    }
}
