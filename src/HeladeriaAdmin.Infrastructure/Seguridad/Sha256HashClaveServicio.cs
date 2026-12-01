using System.Security.Cryptography;
using System.Text;
using HeladeriaAdmin.Application.Abstracciones;

namespace HeladeriaAdmin.Infrastructure.Seguridad;

/// <summary>
/// Hash de claves con SHA256 y salt aleatorio por usuario.
/// Formato almacenado: saltBase64:hashBase64
/// </summary>
public sealed class Sha256HashClaveServicio : IHashClaveServicio
{
    private const int SaltBytes = 16;

    public string GenerarHash(string clave)
    {
        ArgumentException.ThrowIfNullOrEmpty(clave);

        var salt = RandomNumberGenerator.GetBytes(SaltBytes);
        var hash = CalcularHash(salt, clave);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string clave, string hashAlmacenado)
    {
        if (string.IsNullOrEmpty(clave) || string.IsNullOrEmpty(hashAlmacenado))
        {
            return false;
        }

        var partes = hashAlmacenado.Split(':', 2);
        if (partes.Length != 2)
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(partes[0]);
            var hashEsperado = Convert.FromBase64String(partes[1]);
            var hashCalculado = CalcularHash(salt, clave);
            return CryptographicOperations.FixedTimeEquals(hashEsperado, hashCalculado);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] CalcularHash(byte[] salt, string clave)
    {
        var claveBytes = Encoding.UTF8.GetBytes(clave);
        var buffer = new byte[salt.Length + claveBytes.Length];
        Buffer.BlockCopy(salt, 0, buffer, 0, salt.Length);
        Buffer.BlockCopy(claveBytes, 0, buffer, salt.Length, claveBytes.Length);
        return SHA256.HashData(buffer);
    }
}
