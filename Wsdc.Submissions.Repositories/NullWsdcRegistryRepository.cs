using Wsdc.Submissions.Models.Domain;
using Wsdc.Submissions.Repositories.Abstract;

namespace Wsdc.Submissions.Repositories;

/// <summary>
/// Placeholder registry that holds no events.
/// </summary>
/// <remarks>
/// The WSDC's registry of sanctioned events is not yet available to this service. Until a real
/// source is connected, every lookup misses and the event-details comparison is skipped, so no
/// submission is flagged on the basis of data we do not have. Swap this registration in the
/// composition root once the registry is reachable.
/// </remarks>
public class NullWsdcRegistryRepository : IWsdcRegistryRepository
{
    /// <inheritdoc/>
    public Task<RegisteredEvent?> GetEventAsync(string eventId)
    {
        return Task.FromResult<RegisteredEvent?>(null);
    }
}
