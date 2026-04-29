namespace ReembolsoExpress.Api.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}