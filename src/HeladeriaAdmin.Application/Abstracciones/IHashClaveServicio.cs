namespace HeladeriaAdmin.Application.Abstracciones;

public interface IHashClaveServicio
{
    string GenerarHash(string clave);
    bool Verificar(string clave, string hashAlmacenado);
}
