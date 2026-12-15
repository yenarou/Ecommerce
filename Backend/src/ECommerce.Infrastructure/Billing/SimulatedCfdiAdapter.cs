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
        var total = decimal.Round(request.Total, 2, MidpointRounding.AwayFromZero);
        var subtotal = decimal.Round(total / (1 + ivaRate), 2, MidpointRounding.AwayFromZero);
        var tax = decimal.Round(total - subtotal, 2, MidpointRounding.AwayFromZero);

        var result = new CfdiIssueResult(
            "Simulation",
            "SimulationOnly",
            true,
            $"SIM-{request.OrderId.ToString("N")[..12].ToUpperInvariant()}",
            null,
            null,
            subtotal,
            tax,
            total,
            null,
            null,
            $"CFDI 4.0 preview only. Estimated IVA rate: {ivaRate:P0}; prices assumed IVA-inclusive. Not stamped by a PAC or SAT and not valid for tax purposes.");

        return Task.FromResult(result);
    }
}
