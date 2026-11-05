using System.Text.RegularExpressions;

namespace Wsdc.Submissions.Services.Validators.Helpers;

/// <summary>
/// The semantic meaning of a competitor's callback designation.
/// </summary>
public enum CallbackKind
{
    /// <summary>Promoted to the next round.</summary>
    Promoted,

    /// <summary>Not promoted.</summary>
    NotPromoted,

    /// <summary>Promoted as an alternate, carrying a rank of 1-3.</summary>
    Alternate
}

/// <summary>
/// A parsed callback designation.
/// </summary>
/// <param name="Kind">Whether the competitor was promoted, not promoted, or an alternate.</param>
/// <param name="AlternateRank">The alternate ranking (1-3), or null when <paramref name="Kind"/> is not Alternate.</param>
public readonly record struct CallbackValue(CallbackKind Kind, int? AlternateRank);

/// <summary>
/// Parses the free-form <c>Competitor.Callback</c> string into a semantic value.
/// Accepted forms are fixed by the submission rules: promoted (p, P, PROMOTED, y, Y, yes, YES),
/// not promoted (n, N, no, NO), and alternates (A1, A2, A3).
/// </summary>
public static partial class CallbackParser
{
    /// <summary>
    /// The set of accepted callback values, per the submission rules.
    /// </summary>
    [GeneratedRegex(@"^(p|P|PROMOTED|y|Y|yes|YES|n|N|no|NO|A[1-3])$")]
    public static partial Regex AcceptedPattern();

    /// <summary>
    /// Attempts to parse a raw callback string into its semantic value.
    /// </summary>
    /// <param name="raw">The submitted callback string.</param>
    /// <param name="value">The parsed value when parsing succeeds.</param>
    /// <returns><c>true</c> when <paramref name="raw"/> is an accepted callback value.</returns>
    public static bool TryParse(string? raw, out CallbackValue value)
    {
        value = default;

        if (string.IsNullOrEmpty(raw) || !AcceptedPattern().IsMatch(raw))
        {
            return false;
        }

        if (raw[0] == 'A')
        {
            value = new CallbackValue(CallbackKind.Alternate, raw[1] - '0');
            return true;
        }

        var promoted = raw is "p" or "P" or "PROMOTED" or "y" or "Y" or "yes" or "YES";
        value = new CallbackValue(promoted ? CallbackKind.Promoted : CallbackKind.NotPromoted, null);
        return true;
    }
}
