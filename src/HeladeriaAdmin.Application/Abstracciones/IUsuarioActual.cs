namespace HeladeriaAdmin.Application.Abstracciones;

public interface IUsuarioActual
{
    bool EstaAutenticado { get; }
    Guid? Id { get; }
    string NombreUsuario { get; }
}
