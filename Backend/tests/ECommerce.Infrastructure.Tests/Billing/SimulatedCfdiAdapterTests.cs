using ECommerce.Application.DTOs;
using ECommerce.Infrastructure.Billing;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Tests.Billing;

public class SimulatedCfdiAdapterTests
{
    [Fact]
    public async Task IssueAsync_CalculatesTaxAndBuildsSimulationDocuments()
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
        Assert.NotNull(result.Uuid);
        Assert.True(Guid.TryParse(result.Uuid, out _));
        Assert.NotNull(result.IssuedAt);
        Assert.Equal(100m, result.Subtotal);
        Assert.Equal(16m, result.TaxAmount);
        Assert.Equal(116m, result.Total);
        Assert.Contains("No fue timbrado", result.Message, StringComparison.OrdinalIgnoreCase);

        Assert.NotNull(result.Xml);
        Assert.Contains("<cfdi:Comprobante", result.Xml);
        Assert.Contains("Version=\"4.0\"", result.Xml);
        Assert.Contains("SubTotal=\"100.00\"", result.Xml);
        Assert.Contains("Total=\"116.00\"", result.Xml);
        Assert.Contains("TotalImpuestosTrasladados=\"16.00\"", result.Xml);
        Assert.Contains("<cfdi:Concepto", result.Xml);
        Assert.Contains($"UUID=\"{result.Uuid}\"", result.Xml);
        Assert.Contains("SIMULACIÓN SIN VALIDEZ FISCAL", result.Xml);
        Assert.Contains("SIMULACION_SIN_VALIDEZ_FISCAL", result.Xml);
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
