using Microsoft.Extensions.Logging;
using Wsdc.Submissions.Core;
using Wsdc.Submissions.Models.Domain;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Repositories.Abstract;
using Wsdc.Submissions.Services.Abstract;
using Wsdc.Submissions.Services.Validators.Constants;

namespace Wsdc.Submissions.Services;

/// <summary>
/// Compares submitted event details against the WSDC registry and raises a flag when they differ.
/// </summary>
/// <remarks>
/// Mismatches are warnings, not errors. The rules call for the submission to be accepted and a
/// flag raised for investigation, since the registry record itself may be the stale side.
/// </remarks>
public class EventRegistryChecker : IEventRegistryChecker
{
    private readonly IWsdcRegistryRepository _registry;
    private readonly ILogger<EventRegistryChecker> _logger;

    public EventRegistryChecker(IWsdcRegistryRepository registry, ILogger<EventRegistryChecker> logger)
    {
        _registry = registry ?? throw new ArgumentNullException(nameof(registry));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<List<ServiceError>> CheckAsync(Event @event)
    {
        var warnings = new List<ServiceError>();

        if (@event == null || string.IsNullOrEmpty(@event.Id))
        {
            return warnings;
        }

        var registered = await _registry.GetEventAsync(@event.Id);

        if (registered == null)
        {
            // No record to compare against. Not a finding in itself: the registry source may
            // simply not be connected yet.
            _logger.LogDebug("No registry record found for event {EventId}; skipping details check", @event.Id);
            return warnings;
        }

        Compare(warnings, "EventName", registered.EventName, @event.EventName);
        Compare(warnings, "VenueCity", registered.VenueCity, @event.VenueCity);
        Compare(warnings, "VenueCountry", registered.VenueCountry, @event.VenueCountry);
        CompareDate(warnings, "EventStartDate", registered.EventStartDate, @event.EventStartDate);
        CompareDate(warnings, "EventEndDate", registered.EventEndDate, @event.EventEndDate);

        if (warnings.Count > 0)
        {
            _logger.LogWarning(
                "Submitted event details for {EventId} differ from the registry in {FieldCount} fields",
                @event.Id,
                warnings.Count);
        }

        return warnings;
    }

    /// <summary>
    /// Flags a text field that disagrees with the registry.
    /// </summary>
    private static void Compare(List<ServiceError> warnings, string field, string expected, string actual)
    {
        if (string.IsNullOrEmpty(expected) || string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        warnings.Add(Mismatch(field, expected, actual));
    }

    /// <summary>
    /// Flags a date field that disagrees with the registry, compared as a calendar date.
    /// </summary>
    private static void CompareDate(List<ServiceError> warnings, string field, DateTime expected, DateTime actual)
    {
        if (expected == default || expected.Date == actual.Date)
        {
            return;
        }

        warnings.Add(Mismatch(field, expected.ToString("yyyy-MM-dd"), actual.ToString("yyyy-MM-dd")));
    }

    /// <summary>
    /// Builds the mismatch finding.
    /// </summary>
    private static ServiceError Mismatch(string field, string expected, string actual)
    {
        return new ServiceError(
            ValidationErrorCodes.EventDetailsMismatch,
            $"Submitted {field} '{actual}' does not match the WSDC registry value '{expected}'. Flagged for review.",
            $"Event.{field}",
            ErrorSeverity.Warning);
    }
}
