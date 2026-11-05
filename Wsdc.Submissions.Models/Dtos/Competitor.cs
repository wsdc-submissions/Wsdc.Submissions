using System.Text.Json.Serialization;

namespace Wsdc.Submissions.Models.Dtos;

/// <summary>
/// Represents a competitor (individual or couple) in a round.
/// </summary>
public class Competitor
{
    /// <summary>
    /// Callback designation for this competitor, used in preliminary rounds.
    /// Promoted: "p", "P", "PROMOTED", "y", "Y", "yes", "YES".
    /// Not promoted: "n", "N", "no", "NO".
    /// Alternate: "A1", "A2", "A3".
    /// Must be empty for final rounds.
    /// </summary>
    [JsonPropertyName("callback")]
    public string? Callback { get; set; }

    /// <summary>
    /// List of participants (dancers) in this competitor entry.
    /// </summary>
    [JsonPropertyName("participants")]
    public List<Participant> Participants { get; set; } = [];

    /// <summary>
    /// List of judge scoring entries for this competitor.
    /// </summary>
    [JsonPropertyName("scoringEntries")]
    public List<ScoringEntry> ScoringEntries { get; set; } = [];

    /// <summary>
    /// The competitor's final placement/position in the round based on their scores.
    /// </summary>
    [JsonPropertyName("rank")]
    public int Rank { get; set; }
}
