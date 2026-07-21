using System.Text.RegularExpressions;

namespace Wsdc.Submissions.Services.Validators;

/// <summary>
/// Source-generated regular expressions for the field formats defined by the
/// submission rules (see Validators/Docs/RULES.md, "Field Validation Rules").
/// </summary>
public static partial class ValidationPatterns
{
    /// <summary>
    /// Event key: a WSDC-issued UUID, an underscore, then the submission year and month.
    /// Example: <c>3f2504e0-4f89-11d3-9a0c-0305e82c3301_202605</c>
    /// </summary>
    [GeneratedRegex(@"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}_(19|20)\d{2}(0[1-9]|1[0-2])$")]
    public static partial Regex EventKey();

    /// <summary>
    /// General free text: letters, numbers, punctuation, symbols and separators.
    /// Used for event and venue text fields.
    /// </summary>
    [GeneratedRegex(@"^[\p{L}\p{N}\p{P}\p{S}\p{Z}]+$")]
    public static partial Regex GeneralText();

    /// <summary>
    /// Person name: letters, combining marks, spaces, periods, apostrophes and hyphens.
    /// Used for participant and judge names.
    /// </summary>
    [GeneratedRegex(@"^[\p{L}\p{M} .'\-]+$")]
    public static partial Regex PersonName();

    /// <summary>
    /// Non-registry division label.
    /// </summary>
    [GeneratedRegex(@"^[\p{L}\p{N} .'\-]+$")]
    public static partial Regex DivisionLabel();

    /// <summary>
    /// WSDC identifier: 1-6 digits.
    /// </summary>
    [GeneratedRegex(@"^[0-9]{1,6}$")]
    public static partial Regex WsdcId();

    /// <summary>
    /// Phone number in E.164-ish international format.
    /// </summary>
    [GeneratedRegex(@"^\+?[0-9]{7,20}$")]
    public static partial Regex Phone();

    /// <summary>
    /// Correlation identifier: printable ASCII plus Latin-1 supplement.
    /// </summary>
    [GeneratedRegex(@"^[\x20-\x7E\xA0-\xFF]+$")]
    public static partial Regex CorrelationId();

    /// <summary>
    /// ISO 3166-1 alpha-2 country code shape. Membership is checked separately.
    /// </summary>
    [GeneratedRegex(@"^[A-Z]{2}$")]
    public static partial Regex CountryCode();

    /// <summary>
    /// Competitor rank / placement: a positive integer with no leading zeros.
    /// </summary>
    [GeneratedRegex(@"^[1-9][0-9]*$")]
    public static partial Regex Rank();

    /// <summary>
    /// Preliminary round judge score, per the WSDC callback system point values.
    /// </summary>
    [GeneratedRegex(@"^(10|4\.5|4\.3|4\.2|0)$")]
    public static partial Regex PrelimScore();

    /// <summary>
    /// Final round judge score: a positive integer placement with no leading zeros.
    /// </summary>
    [GeneratedRegex(@"^[1-9]\d*$")]
    public static partial Regex FinalsScore();
}
