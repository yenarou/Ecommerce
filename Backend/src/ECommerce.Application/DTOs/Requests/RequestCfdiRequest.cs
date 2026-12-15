namespace ECommerce.Application.DTOs.Requests;

public record RequestCfdiRequest(
    Guid OrderId,
    string Rfc,
    string LegalName,
    string TaxRegime,
    string PostalCode,
    string CfdiUse,
    string PaymentForm,
    string Email);
