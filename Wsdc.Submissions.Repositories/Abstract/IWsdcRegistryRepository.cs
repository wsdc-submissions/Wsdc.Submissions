using Wsdc.Submissions.Models.Domain;

namespace Wsdc.Submissions.Repositories.Abstract;

/// <summary>
/// Access to the WSDC's record of sanctioned registry events.
/// </summary>
public interface IWsdcRegistryRepository
{
    /// <summary>
    /// Looks up a sanctioned event by its event key.
    /// </summary>
    /// <param name="eventId">Event key in the format [UUID]_[YYYYMM].</param>
    /// <returns>The registered event, or null when the registry holds no matching record.</returns>
    Task<RegisteredEvent?> GetEventAsync(string eventId);
}
