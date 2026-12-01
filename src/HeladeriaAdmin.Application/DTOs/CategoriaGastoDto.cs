namespace HeladeriaAdmin.Application.DTOs;

public sealed class CategoriaGastoDto
{
    public Guid Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public bool Activa { get; init; }
}

public sealed class CategoriaGastoEscrituraDto
{
    public string Nombre { get; set; } = string.Empty;
    public bool Activa { get; set; } = true;
}
