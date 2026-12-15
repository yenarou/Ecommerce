using System.Globalization;
using System.Security;
using System.Text;
using ECommerce.Application.DTOs;

namespace ECommerce.Infrastructure.Billing;

internal sealed record SimulatedCfdiLine(CfdiConcept Concept, decimal NetAmount, decimal TaxAmount);

internal static class SimulatedCfdiXmlBuilder
{
    // Fictitious issuer used only for the demo preview.
    private const string EmisorRfc = "HYA010101AB3";
    private const string EmisorNombre = "HILO Y ALMA (SIMULACIÓN SIN VALIDEZ FISCAL)";
    private const string EmisorRegimenFiscal = "601";
    private const string LugarExpedicion = "44100";
    private const string ClaveProdServ = "01010101";
    private const string ClaveUnidad = "H87";
    private const string Unidad = "Pieza";

    public static (decimal Subtotal, decimal Tax, decimal Total, IReadOnlyList<SimulatedCfdiLine> Lines) Calculate(
        CfdiIssueRequest request,
        decimal ivaRate)
    {
        var lines = request.Concepts.Select(concept =>
        {
            var gross = decimal.Round(concept.Amount, 2, MidpointRounding.AwayFromZero);
            var net = decimal.Round(gross / (1 + ivaRate), 2, MidpointRounding.AwayFromZero);

            return new SimulatedCfdiLine(concept, net, gross - net);
        }).ToArray();

        if (lines.Length == 0)
        {
            var grossTotal = decimal.Round(request.Total, 2, MidpointRounding.AwayFromZero);
            var net = decimal.Round(grossTotal / (1 + ivaRate), 2, MidpointRounding.AwayFromZero);
            lines =
            [
                new SimulatedCfdiLine(
                    new CfdiConcept("Productos y servicios", 1, net, net),
                    net,
                    grossTotal - net)
            ];
        }

        var subtotal = lines.Sum(line => line.NetAmount);
        var tax = lines.Sum(line => line.TaxAmount);

        return (subtotal, tax, subtotal + tax, lines);
    }

    public static string Build(
        CfdiIssueRequest request,
        decimal ivaRate,
        string folio,
        Guid uuid,
        DateTime issuedAt,
        decimal subtotal,
        decimal tax,
        decimal total,
        IReadOnlyList<SimulatedCfdiLine> lines)
    {
        var issued = issuedAt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
        var builder = new StringBuilder();

        builder.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
        builder.AppendLine("<!-- DOCUMENTO DE SIMULACIÓN. NO FUE TIMBRADO ANTE EL SAT Y NO TIENE VALIDEZ FISCAL. -->");
        builder.Append("<cfdi:Comprobante")
            .Append(" xmlns:cfdi=\"http://www.sat.gob.mx/cfd/4\"")
            .Append(" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"")
            .Append(" xsi:schemaLocation=\"http://www.sat.gob.mx/cfd/4 http://www.sat.gob.mx/sitio_internet/cfd/4/cfdv40.xsd\"")
            .Append(" Version=\"4.0\"")
            .Append(" Serie=\"SIM\"")
            .Append($" Folio=\"{Escape(folio)}\"")
            .Append($" Fecha=\"{issued}\"")
            .Append($" FormaPago=\"{Escape(request.PaymentForm)}\"")
            .Append(" NoCertificado=\"00000000000000000000\"")
            .Append(" Certificado=\"\"")
            .Append($" SubTotal=\"{Money(subtotal)}\"")
            .Append($" Moneda=\"{Escape(request.Currency)}\"")
            .Append($" Total=\"{Money(total)}\"")
            .Append(" TipoDeComprobante=\"I\"")
            .Append(" Exportacion=\"01\"")
            .Append($" MetodoPago=\"{Escape(request.PaymentMethod)}\"")
            .Append($" LugarExpedicion=\"{LugarExpedicion}\">")
            .AppendLine();

        builder.Append("  <cfdi:Emisor")
            .Append($" Rfc=\"{EmisorRfc}\"")
            .Append($" Nombre=\"{Escape(EmisorNombre)}\"")
            .Append($" RegimenFiscal=\"{EmisorRegimenFiscal}\"/>")
            .AppendLine();

        builder.Append("  <cfdi:Receptor")
            .Append($" Rfc=\"{Escape(request.ReceiverRfc)}\"")
            .Append($" Nombre=\"{Escape(request.ReceiverName)}\"")
            .Append($" DomicilioFiscalReceptor=\"{Escape(request.ReceiverPostalCode)}\"")
            .Append($" RegimenFiscalReceptor=\"{Escape(request.ReceiverTaxRegime)}\"")
            .Append($" UsoCFDI=\"{Escape(request.CfdiUse)}\"/>")
            .AppendLine();

        builder.AppendLine("  <cfdi:Conceptos>");
        foreach (var line in lines)
        {
            var quantity = line.Concept.Quantity;
            var unitPrice = quantity > 0 ? line.NetAmount / quantity : line.NetAmount;

            builder.Append("    <cfdi:Concepto")
                .Append($" ClaveProdServ=\"{ClaveProdServ}\"")
                .Append($" Cantidad=\"{Quantity(quantity)}\"")
                .Append($" ClaveUnidad=\"{ClaveUnidad}\"")
                .Append($" Unidad=\"{Unidad}\"")
                .Append($" Descripcion=\"{Escape(line.Concept.Description)}\"")
                .Append($" ValorUnitario=\"{Amount(unitPrice)}\"")
                .Append($" Importe=\"{Money(line.NetAmount)}\"")
                .Append(" ObjetoImp=\"02\">")
                .AppendLine();
            builder.AppendLine("      <cfdi:Impuestos>");
            builder.AppendLine("        <cfdi:Traslados>");
            builder.Append("          <cfdi:Traslado")
                .Append($" Base=\"{Money(line.NetAmount)}\"")
                .Append(" Impuesto=\"002\"")
                .Append(" TipoFactor=\"Tasa\"")
                .Append($" TasaOCuota=\"{Rate(ivaRate)}\"")
                .Append($" Importe=\"{Money(line.TaxAmount)}\"/>")
                .AppendLine();
            builder.AppendLine("        </cfdi:Traslados>");
            builder.AppendLine("      </cfdi:Impuestos>");
            builder.AppendLine("    </cfdi:Concepto>");
        }
        builder.AppendLine("  </cfdi:Conceptos>");

        builder.Append("  <cfdi:Impuestos TotalImpuestosTrasladados=\"").Append(Money(tax)).AppendLine("\">");
        builder.AppendLine("    <cfdi:Traslados>");
        builder.Append("      <cfdi:Traslado")
            .Append($" Base=\"{Money(subtotal)}\"")
            .Append(" Impuesto=\"002\"")
            .Append(" TipoFactor=\"Tasa\"")
            .Append($" TasaOCuota=\"{Rate(ivaRate)}\"")
            .Append($" Importe=\"{Money(tax)}\"/>")
            .AppendLine();
        builder.AppendLine("    </cfdi:Traslados>");
        builder.AppendLine("  </cfdi:Impuestos>");

        builder.AppendLine("  <cfdi:Complemento>");
        builder.Append("    <tfd:TimbreFiscalDigital")
            .Append(" xmlns:tfd=\"http://www.sat.gob.mx/TimbreFiscalDigital\"")
            .Append(" Version=\"1.1\"")
            .Append($" UUID=\"{uuid}\"")
            .Append($" FechaTimbrado=\"{issued}\"")
            .Append(" RfcProvCertif=\"SIM010101000\"")
            .Append(" SelloCFD=\"SIMULACION_SIN_VALIDEZ_FISCAL\"")
            .Append(" NoCertificadoSAT=\"00000000000000000000\"")
            .Append(" SelloSAT=\"SIMULACION_SIN_VALIDEZ_FISCAL\"/>")
            .AppendLine();
        builder.AppendLine("  </cfdi:Complemento>");

        builder.AppendLine("  <cfdi:Addenda>");
        builder.Append("    <sim:Simulacion")
            .Append(" xmlns:sim=\"https://hilo-y-alma.fly.dev/cfdi/simulacion\"")
            .Append($" Folio=\"{Escape(folio)}\"")
            .Append($" UUID=\"{uuid}\"")
            .Append(" Aviso=\"Documento de simulación sin validez fiscal. No fue timbrado ante el SAT.\"/>")
            .AppendLine();
        builder.AppendLine("  </cfdi:Addenda>");

        builder.AppendLine("</cfdi:Comprobante>");

        return builder.ToString();
    }

    private static string Escape(string? value)
    {
        return SecurityElement.Escape(value ?? string.Empty);
    }

    private static string Money(decimal value)
    {
        return value.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private static string Amount(decimal value)
    {
        return value.ToString("0.000000", CultureInfo.InvariantCulture);
    }

    private static string Quantity(decimal value)
    {
        return value.ToString("0.######", CultureInfo.InvariantCulture);
    }

    private static string Rate(decimal value)
    {
        return value.ToString("0.000000", CultureInfo.InvariantCulture);
    }
}
