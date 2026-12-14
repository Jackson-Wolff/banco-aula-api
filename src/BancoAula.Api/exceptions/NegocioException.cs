namespace BancoAula.Api.Exceptions;

public class NegocioException : Exception
{
    public NegocioException(string message) : base(message) { }
}