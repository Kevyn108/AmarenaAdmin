namespace HeladeriaAdmin.Application.Excepciones;

public sealed class NegocioException : Exception
{
    public NegocioException(string message) : base(message)
    {
    }
}
