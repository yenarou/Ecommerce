using System.Text.RegularExpressions;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.ValueObjects;

public sealed record Rfc
{
    private static readonly Regex Pattern =
        new(@"^[A-Z&Ñ]{3,4}(?<date>[0-9]{6})[A-Z0-9]{3}$", RegexOptions.Compiled);

    // SAT dictionary used to compute the verification digit (last RFC character).
    private const string Dictionary = "0123456789ABCDEFGHIJKLMN&OPQRSTUVWXYZ Ñ";

    // Generic RFCs issued by SAT for the general public and foreign residents.
    // They are valid even though they do not satisfy the verification-digit algorithm.
    private static readonly HashSet<string> GenericRfcs = ["XAXX010101000", "XEXX010101000"];

    private Rfc(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Rfc Create(string value)
    {
        if (!IsValid(value))
            throw new InvalidRfcException(value);

        return new Rfc(value.Trim().ToUpperInvariant());
    }

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var normalized = value.Trim().ToUpperInvariant();
        var match = Pattern.Match(normalized);
        if (!match.Success)
            return false;

        if (GenericRfcs.Contains(normalized))
            return true;

        return HasValidDate(match.Groups["date"].Value)
            && HasValidVerificationDigit(normalized);
    }

    private static bool HasValidDate(string date)
    {
        // The year only matters to validate leap years; the RFC stores two digits.
        var year = 2000 + int.Parse(date[..2]);
        var month = int.Parse(date.Substring(2, 2));
        var day = int.Parse(date.Substring(4, 2));

        return month is >= 1 and <= 12
            && day >= 1
            && day <= DateTime.DaysInMonth(year, month);
    }

    private static bool HasValidVerificationDigit(string rfc)
    {
        var body = rfc[..^1];

        // Legal entities (12 characters) are padded with a space before calculating.
        if (rfc.Length == 12)
            body = " " + body;

        var sum = 0;
        for (var i = 0; i < body.Length; i++)
        {
            var index = Dictionary.IndexOf(body[i]);
            if (index < 0)
                return false;

            sum += index * (13 - i);
        }

        var expected = 11 - (sum % 11);
        var checkDigit = expected switch
        {
            11 => '0',
            10 => 'A',
            _ => (char)('0' + expected)
        };

        return rfc[^1] == checkDigit;
    }

    public override string ToString()
    {
        return Value;
    }
}
