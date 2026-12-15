namespace ECommerce.Domain.Exceptions;

public class EmailNotVerifiedException : DomainException
{
    public EmailNotVerifiedException(string email)
        : base($"El correo {email} todavía no está verificado. Revisa tu bandeja de entrada.")
    {
    }
}
