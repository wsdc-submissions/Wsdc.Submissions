using Wsdc.Submissions.Core;
using Wsdc.Submissions.Models.Dtos;

namespace Wsdc.Submissions.Services.Abstract;

/// <summary>
/// Compares a submission's event details against the WSDC's record of the sanctioned event.
/// </summary>
public interface IEventRegistryChecker
{
    /// <summary>
    /// Checks the submitted event details against the registry.
    /// </summary>
    /// <param name="event">The submitted event.</param>
    /// <returns>
    /// Non-blocking findings where the submission disagrees with the registry. Empty when the
    /// details match or the registry holds no record to compare against.
    /// </returns>
    Task<List<ServiceError>> CheckAsync(Event @event);
}
