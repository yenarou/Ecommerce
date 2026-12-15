namespace ECommerce.Application.DTOs;

public record CfdiConcept(
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal Amount);

public record CfdiIssueRequest(
    Guid OrderId,
    string IdempotencyKey,
    string Currency,
    DateTime OrderDate,
    string ReceiverRfc,
    string ReceiverName,
    string ReceiverTaxRegime,
    string ReceiverPostalCode,
    string CfdiUse,
    string PaymentForm,
    string PaymentMethod,
    string Email,
    decimal Total,
    IReadOnlyCollection<CfdiConcept> Concepts);

public record CfdiIssueResult(
    string Provider,
    string Status,
    bool IsSimulation,
    string? Folio,
    string? Uuid,
    DateTime? IssuedAt,
    decimal Subtotal,
    decimal TaxAmount,
    decimal Total,
    string? Xml,
    string? PdfUrl,
    string Message);
