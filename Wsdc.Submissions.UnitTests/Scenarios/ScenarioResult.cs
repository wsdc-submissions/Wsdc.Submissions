using FluentValidation;
using FluentValidation.Results;

namespace Wsdc.Submissions.UnitTests.Scenarios;

/// <summary>
/// A validation outcome split the way the services split it: blocking errors on one side,
/// non-blocking warnings on the other.
/// </summary>
/// <param name="BlockingCodes">Error codes that would cause the submission to be rejected.</param>
/// <param name="WarningCodes">Error codes flagged for follow-up that still permit submission.</param>
/// <param name="Report">A readable dump of every finding, used in assertion messages.</param>
public readonly record struct ScenarioResult(
    IReadOnlyList<string> BlockingCodes,
    IReadOnlyList<string> WarningCodes,
    string Report)
{
    /// <summary>
    /// Splits a FluentValidation result by severity.
    /// </summary>
    public static ScenarioResult From(ValidationResult result)
    {
        var blocking = result.Errors
            .Where(e => e.Severity == Severity.Error)
            .Select(e => e.ErrorCode)
            .ToList();

        var warnings = result.Errors
            .Where(e => e.Severity is Severity.Warning or Severity.Info)
            .Select(e => e.ErrorCode)
            .ToList();

        var report = string.Join(
            Environment.NewLine,
            result.Errors.Select(e => $"[{e.Severity}] {e.ErrorCode} @ {e.PropertyName}: {e.ErrorMessage}"));

        return new ScenarioResult(blocking, warnings, report);
    }
}
