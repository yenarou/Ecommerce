using ECommerce.Application.DTOs;
using ECommerce.Infrastructure.Billing;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Tests.Billing;

public class SimulatedCfdiAdapterTests
{
    [Fact]
    public async Task IssueAsync_CalculatesTaxFromGrossTotalWithoutCreatingOfficialIdentifiers()
    {
        var adapter = new SimulatedCfdiAdapter(Options.Create(new CfdiOptions { SimulationIvaRate = 0.16m }));
        var request = new CfdiIssueRequest(
            Guid.Parse("d8ba2b0f-3bb5-4b9b-aa43-5afef5e31044"),
            "d8ba2b0f3bb54b9baa435afef5e31044",
            "MXN",
            DateTime.UtcNow,
            "XAXX010101000",
            "CLIENTE DE PRUEBA",
            "616",
            "44100",
            "G03",
            "03",
            "PUE",
            "cliente@example.com",
            116m,
            [new CfdiConcept("Producto", 1, 116m, 116m)]);

        var result = await adapter.IssueAsync(request);

        Assert.Equal("SimulationOnly", result.Status);
        Assert.True(result.IsSimulation);
        Assert.Null(result.Uuid);
        Assert.Null(result.Xml);
        Assert.Equal(100m, result.Subtotal);
        Assert.Equal(16m, result.TaxAmount);
        Assert.Equal(116m, result.Total);
        Assert.Contains("Not stamped", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task IssueAsync_RejectsInvalidConfiguredTaxRate()
    {
        var adapter = new SimulatedCfdiAdapter(Options.Create(new CfdiOptions { SimulationIvaRate = 1.5m }));
        var request = new CfdiIssueRequest(
            Guid.NewGuid(), "stable-key", "MXN", DateTime.UtcNow, "XAXX010101000", "CLIENTE", "616", "44100",
            "G03", "03", "PUE", "cliente@example.com", 116m, []);

        await Assert.ThrowsAsync<InvalidOperationException>(() => adapter.IssueAsync(request));
    }
}
