namespace HeladeriaAdmin.Domain.Entidades;

public class CategoriaGasto : EntidadAuditable
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activa { get; set; } = true;

    public ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();
}
