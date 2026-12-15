namespace ECommerce.Application.DTOs.Responses;

public record CfdiResponse(
    Guid OrderId,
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
