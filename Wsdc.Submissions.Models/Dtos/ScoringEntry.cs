using System.Text.Json.Serialization;
using Wsdc.Submissions.Models.Enums;

namespace Wsdc.Submissions.Models.Dtos;

/// <summary>
/// Represents a single judge's score for a competitor in a round
/// </summary>
public class ScoringEntry
{
    /// <summary>
    /// WSDC ID of the judge, when they have one. Optional.
    /// </summary>
    [JsonPropertyName("judgeWsdcId")]
    public string JudgeWsdcId { get; set; } = string.Empty;

    /// <summary>
    /// Full name of the judge
    /// </summary>
    [JsonPropertyName("judgeName")]
    public string JudgeName { get; set; } = string.Empty;

    /// <summary>
    /// Judging role of this entry (Judge, ChiefJudge, or RawScoreJudge)
    /// </summary>
    [JsonPropertyName("judgeType")]
    public JudgeType JudgeType { get; set; }

    /// <summary>
    /// Score value - string representing score
    /// For non-finals: "10", "4.5", "4.3", "4.2", "0"
    /// For finals: positive integer as string (e.g., "1", "2", "3")
    /// Validated by FluentValidation based on round type
    /// </summary>
    [JsonPropertyName("score")]
    public string Score { get; set; } = string.Empty;

    /// <summary>
    /// Rule violation noted against the competitor by this judge (e.g. lift or timing
    /// infractions). Reporting purposes only.
    /// </summary>
    [JsonPropertyName("violation")]
    public string? Violation { get; set; }

    /// <summary>
    /// Correlates judge entries across a submission. Ideally a scoring-system generated
    /// UUID/GUID, used to disambiguate judges sharing a name who have no WSDC ID.
    /// </summary>
    [JsonPropertyName("correlationId")]
    public string? CorrelationId { get; set; }
}
