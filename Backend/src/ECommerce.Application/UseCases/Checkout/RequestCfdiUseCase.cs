using System.Text.RegularExpressions;
using ECommerce.Application.DTOs;
using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.DTOs.Responses;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.UseCases.Checkout;

public class RequestCfdiUseCase(
    ICurrentUser currentUser,
    IOrderRepository orderRepository,
    ICfdiAdapter cfdiAdapter)
{
    private static readonly Regex RfcPattern = new("^[A-Z&Ñ]{3,4}\\d{6}[A-Z0-9]{3}$", RegexOptions.Compiled);
    private static readonly Regex PostalCodePattern = new("^\\d{5}$", RegexOptions.Compiled);
    private static readonly Regex CfdiUsePattern = new("^[A-Z]\\d{2}$", RegexOptions.Compiled);
    private static readonly HashSet<string> TaxRegimes =
    [
        "601", "603", "605", "606", "607", "608", "610", "611", "612", "614", "615", "616",
        "620", "621", "622", "623", "624", "625", "626", "628", "629", "630", "631", "632"
    ];
    private static readonly HashSet<string> CfdiUses =
    [
        "G01", "G02", "G03", "I01", "I02", "I03", "I04", "I05", "I06", "I07", "I08",
        "D01", "D02", "D03", "D04", "D05", "D06", "D07", "D08", "D09", "D10", "S01", "CP01", "CN01"
    ];
    private static readonly HashSet<string> PaymentForms =
    [
        "01", "02", "03", "04", "05", "06", "08", "12", "13", "14", "15",
        "17", "23", "24", "25", "26", "27", "28", "29", "30", "31"
    ];

    public async Task<CfdiResponse> Execute(RequestCfdiRequest request, CancellationToken cancellationToken = default)
    {
        Validate(request);

        var user = await currentUser.GetUserAsync();
        var order = await orderRepository.GetById(request.OrderId);

        if (order is null || order.User.Id != user.Id)
            throw new InvalidOperationException("Order not found.");

        if (order.Status == OrderStatus.Pending || order.Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Only paid, non-cancelled orders can be invoiced.");

        var concepts = order.Items.Select(item =>
        {
            var unitPrice = item.UnitPrice.Amount + (item.Customization?.AdditionalPrice ?? 0m);
            var description = item.Product.Name;

            if (!string.IsNullOrWhiteSpace(item.Customization?.Description))
                description += $" - {item.Customization.Description}";
            if (item.Customization?.IsWrap == true)
                description += " - Envoltura para regalo";

            return new CfdiConcept(
                description,
                item.Quantity.Value,
                unitPrice,
                decimal.Round(unitPrice * item.Quantity.Value, 2, MidpointRounding.AwayFromZero));
        }).ToArray();

        var issueRequest = new CfdiIssueRequest(
            order.Id,
            order.Id.ToString("N"),
            order.Total.Currency,
            order.CreatedAt,
            request.Rfc.Trim().ToUpperInvariant(),
            request.LegalName.Trim().ToUpperInvariant(),
            request.TaxRegime.Trim(),
            request.PostalCode.Trim(),
            request.CfdiUse.Trim().ToUpperInvariant(),
            request.PaymentForm.Trim(),
            "PUE",
            request.Email.Trim(),
            order.Total.Amount,
            concepts);

        var result = await cfdiAdapter.IssueAsync(issueRequest, cancellationToken);

        return new CfdiResponse(
            order.Id,
            result.Provider,
            result.Status,
            result.IsSimulation,
            result.Folio,
            result.Uuid,
            result.IssuedAt,
            result.Subtotal,
            result.TaxAmount,
            result.Total,
            result.Xml,
            result.PdfUrl,
            result.Message);
    }

    private static void Validate(RequestCfdiRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.OrderId == Guid.Empty)
            throw new ArgumentException("Order ID is required.", nameof(request.OrderId));
        if (string.IsNullOrWhiteSpace(request.Rfc) || !RfcPattern.IsMatch(request.Rfc.Trim().ToUpperInvariant()))
            throw new ArgumentException("RFC must have a valid Mexican RFC format.", nameof(request.Rfc));
        if (string.IsNullOrWhiteSpace(request.LegalName) || request.LegalName.Trim().Length > 254)
            throw new ArgumentException("Tax name is required and must be 254 characters or fewer.", nameof(request.LegalName));
        if (string.IsNullOrWhiteSpace(request.TaxRegime) || !TaxRegimes.Contains(request.TaxRegime.Trim()))
            throw new ArgumentException("Tax regime must be a supported SAT code.", nameof(request.TaxRegime));
        if (string.IsNullOrWhiteSpace(request.PostalCode) || !PostalCodePattern.IsMatch(request.PostalCode.Trim()))
            throw new ArgumentException("Tax postal code must contain five digits.", nameof(request.PostalCode));
        if (string.IsNullOrWhiteSpace(request.CfdiUse)
            || !CfdiUsePattern.IsMatch(request.CfdiUse.Trim().ToUpperInvariant())
            || !CfdiUses.Contains(request.CfdiUse.Trim().ToUpperInvariant()))
            throw new ArgumentException("CFDI use must be a supported SAT code such as G03 or S01.", nameof(request.CfdiUse));
        if (string.IsNullOrWhiteSpace(request.PaymentForm) || !PaymentForms.Contains(request.PaymentForm.Trim()))
            throw new ArgumentException("Payment form must be a valid SAT code.", nameof(request.PaymentForm));
        if (string.IsNullOrWhiteSpace(request.Email)
            || request.Email.Length > 254
            || !System.Net.Mail.MailAddress.TryCreate(request.Email.Trim(), out _))
            throw new ArgumentException("A valid invoice delivery email is required.", nameof(request.Email));
    }
}
