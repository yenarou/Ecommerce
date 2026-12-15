namespace ECommerce.Domain.Exceptions;

public class InvalidEmailVerificationTokenException : DomainException
{
    public InvalidEmailVerificationTokenException()
        : base("El enlace de verificación no es válido o ya expiró. Solicita uno nuevo.")
    {
    }
}
