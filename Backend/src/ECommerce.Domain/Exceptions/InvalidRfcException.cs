namespace ECommerce.Domain.Exceptions;

public class InvalidRfcException(string rfc) : DomainException($"Invalid Mexican RFC: {rfc}")
{
    public string Rfc { get; } = rfc;
}
