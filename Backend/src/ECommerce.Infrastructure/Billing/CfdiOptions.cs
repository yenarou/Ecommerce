namespace ECommerce.Infrastructure.Billing;

public sealed class CfdiOptions
{
    public string Provider { get; set; } = "Simulation";
    public decimal SimulationIvaRate { get; set; } = 0.16m;
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}
