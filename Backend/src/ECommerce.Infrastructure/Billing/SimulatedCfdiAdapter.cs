using System.Security.Cryptography;
using System.Text;
using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Billing;

public sealed class SimulatedCfdiAdapter(IOptions<CfdiOptions> options) : ICfdiAdapter
{
    public Task<CfdiIssueResult> IssueAsync(CfdiIssueRequest request, CancellationToken cancellationToken = default)
    {
        var ivaRate = options.Value.SimulationIvaRate;
        if (ivaRate is < 0 or > 1)
            throw new InvalidOperationException("Cfdi:SimulationIvaRate must be between 0 and 1.");

        // The simulation treats the storefront's consumer prices as IVA-inclusive.
        // This is an assumption for previews only; real tax treatment must be configured with an accountant.
        var (subtotal, tax, total, lines) = SimulatedCfdiXmlBuilder.Calculate(request, ivaRate);
        var issuedAt = DateTime.UtcNow;
        var folio = $"SIM-{request.OrderId.ToString("N")[..12].ToUpperInvariant()}";
        var uuid = CreateSimulatedUuid(request.OrderId);
        var xml = SimulatedCfdiXmlBuilder.Build(
            request,
            ivaRate,
            folio,
            uuid,
            issuedAt,
            subtotal,
            tax,
            total,
            lines);

        var result = new CfdiIssueResult(
            "Simulation",
            "SimulationOnly",
            true,
            folio,
            uuid.ToString(),
            issuedAt,
            subtotal,
            tax,
            total,
            xml,
            null,
            "CFDI 4.0 de simulación con XML y representación PDF de ejemplo. No fue timbrado ante el SAT y no tiene validez fiscal.");

        return Task.FromResult(result);
    }

    private static Guid CreateSimulatedUuid(Guid orderId)
    {
        // Deterministic so retries of the same order keep the same simulated UUID.
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"{orderId:N}:cfdi-simulation"));
        return new Guid(hash.AsSpan(0, 16));
    }
}
