using System.Text.Json.Serialization;
using Wsdc.Submissions.Models.Enums;

namespace Wsdc.Submissions.Models.Dtos;

/// <summary>
/// Represents a staff member at an event
/// </summary>
public class Staff
{
    /// <summary>
    /// WSDC ID of the staff member, when they have one. Optional.
    /// </summary>
    [JsonPropertyName("wsdcId")]
    public string WsdcId { get; set; } = string.Empty;

    /// <summary>
    /// Type of staff role
    /// </summary>
    [JsonPropertyName("type")]
    public StaffType Type { get; set; }

    /// <summary>
    /// Full name of the staff member
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Email of the staff member
    /// </summary>
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Phone number of the staff member
    /// </summary>
    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Correlates staff entries across a submission. Ideally a scoring-system generated
    /// UUID/GUID, used to disambiguate staff sharing a name who have no WSDC ID.
    /// </summary>
    [JsonPropertyName("correlationId")]
    public string? CorrelationId { get; set; }
}
