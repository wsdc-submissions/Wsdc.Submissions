namespace Wsdc.Submissions.Models.Domain;

/// <summary>
/// An event as the WSDC holds it in the registry, used to check a submission's event details
/// against the sanctioned record.
/// </summary>
public class RegisteredEvent
{
    /// <summary>Event key in the format [UUID]_[YYYYMM].</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Registered event name.</summary>
    public string EventName { get; set; } = string.Empty;

    /// <summary>Registered start date.</summary>
    public DateTime EventStartDate { get; set; }

    /// <summary>Registered end date.</summary>
    public DateTime EventEndDate { get; set; }

    /// <summary>Registered venue city.</summary>
    public string VenueCity { get; set; } = string.Empty;

    /// <summary>Registered venue country as an ISO 3166-1 alpha-2 code.</summary>
    public string VenueCountry { get; set; } = string.Empty;
}
