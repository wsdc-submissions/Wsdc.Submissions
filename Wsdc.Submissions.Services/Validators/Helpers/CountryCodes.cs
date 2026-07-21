using System.Globalization;

namespace Wsdc.Submissions.Services.Validators.Helpers;

/// <summary>
/// ISO 3166-1 alpha-2 country codes recognised by the runtime.
/// </summary>
public static class CountryCodes
{
    private static readonly Lazy<HashSet<string>> Codes = new(BuildCodeSet);

    /// <summary>
    /// Determines whether the supplied value is a recognised ISO 3166-1 alpha-2 country code.
    /// </summary>
    /// <param name="code">The candidate country code.</param>
    /// <returns><c>true</c> when the code is recognised.</returns>
    public static bool IsValid(string? code)
    {
        return !string.IsNullOrEmpty(code) && Codes.Value.Contains(code);
    }

    /// <summary>
    /// Derives the code set from the runtime's region data rather than hard-coding 249 literals.
    /// </summary>
    private static HashSet<string> BuildCodeSet()
    {
        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var culture in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
        {
            try
            {
                codes.Add(new RegionInfo(culture.Name).TwoLetterISORegionName);
            }
            catch (ArgumentException)
            {
                // Culture has no associated region; nothing to contribute.
            }
        }

        return codes;
    }
}
