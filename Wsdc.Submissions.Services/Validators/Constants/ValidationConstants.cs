using Wsdc.Submissions.Models.Enums;

namespace Wsdc.Submissions.Services.Validators.Constants;

/// <summary>
/// Field length limits and cardinality bounds defined by the submission rules
/// (see Validators/Docs/RULES.md).
/// </summary>
public static class ValidationConstants
{
    #region Error Codes

    /// <summary>
    /// Error code for general validation error
    /// </summary>
    public const string ErrorCodeValidationError = "VALIDATION_ERROR";

    /// <summary>
    /// Error code for internal service error
    /// </summary>
    public const string ErrorCodeInternalError = "INTERNAL_ERROR";

    #endregion

    #region String Length Constraints

    /// <summary>Maximum length of the event name.</summary>
    public const int MaxEventNameLength = 255;

    /// <summary>Maximum length of a person's name (staff, participant, judge).</summary>
    public const int MaxPersonNameLength = 100;

    /// <summary>Maximum length of venue name and address lines.</summary>
    public const int MaxVenueTextLength = 255;

    /// <summary>Maximum length of venue city, state/province and postal code.</summary>
    public const int MaxVenueLocalityLength = 100;

    /// <summary>Exact length of an ISO 3166-1 alpha-2 country code.</summary>
    public const int CountryCodeLength = 2;

    /// <summary>Maximum length of a WSDC identifier.</summary>
    public const int MaxWsdcIdLength = 6;

    /// <summary>Maximum length of a judge score.</summary>
    public const int MaxScoreLength = 20;

    /// <summary>Maximum length of a callback designation.</summary>
    public const int MaxCallbackLength = 20;

    /// <summary>Maximum length of a violation note.</summary>
    public const int MaxViolationLength = 255;

    /// <summary>Maximum length of a correlation identifier.</summary>
    public const int MaxCorrelationIdLength = 50;

    /// <summary>Maximum length of a non-registry division label.</summary>
    public const int MaxDivisionLabelLength = 100;

    /// <summary>Maximum length for email fields (RFC 5321 standard).</summary>
    public const int MaxEmailLength = 254;

    /// <summary>Maximum length for phone fields.</summary>
    public const int MaxPhoneLength = 20;

    #endregion

    #region Cardinality Constraints

    /// <summary>Minimum number of registry divisions an event must hold.</summary>
    public const int MinDivisions = 2;

    /// <summary>Maximum number of registry divisions an event may hold.</summary>
    public const int MaxDivisions = 9;

    /// <summary>Minimum number of rounds in a division.</summary>
    public const int MinRounds = 1;

    /// <summary>Maximum number of rounds in a division.</summary>
    public const int MaxRounds = 4;

    /// <summary>Minimum number of participants in a competitor entry.</summary>
    public const int MinParticipants = 1;

    /// <summary>Maximum number of participants in a competitor entry.</summary>
    public const int MaxParticipants = 2;

    /// <summary>Minimum number of scoring entries per competitor.</summary>
    public const int MinScoringEntries = 4;

    /// <summary>Maximum number of scoring entries per competitor.</summary>
    public const int MaxScoringEntries = 20;

    /// <summary>
    /// Minimum number of competitor entries in a preliminary-type round. Preliminary rounds
    /// carry one entry per dancer, so this is five leaders plus five followers.
    /// </summary>
    public const int MinPrelimCompetitors = 10;

    /// <summary>
    /// Minimum number of competitor entries in a final round. Final rounds carry one entry
    /// per couple.
    /// </summary>
    public const int MinFinalsCompetitors = 5;

    /// <summary>Minimum number of unique competitors required in each role.</summary>
    public const int MinCompetitorsPerRole = 5;

    /// <summary>Maximum number of alternates a preliminary round may designate per role.</summary>
    public const int MaxAlternatesPerRole = 3;

    #endregion

    #region Staff Type Validation

    /// <summary>
    /// Current valid staff type name for director staff.
    /// </summary>
    public const string StaffTypeDirector = nameof(StaffType.Director);

    /// <summary>
    /// Current valid staff type name for primary chief judge staff.
    /// </summary>
    public const string StaffTypeChiefJudge = nameof(StaffType.ChiefJudge);

    /// <summary>
    /// Current valid staff type name for secondary chief judge staff.
    /// </summary>
    public const string StaffTypeChiefJudgeSecondary = nameof(StaffType.ChiefJudgeSecondary);

    /// <summary>
    /// Current valid staff type name for raw score judge staff.
    /// </summary>
    public const string StaffTypeRawScoreJudge = nameof(StaffType.RawScoreJudge);

    /// <summary>
    /// Current valid staff type name for scorer staff.
    /// </summary>
    public const string StaffTypeScorer = nameof(StaffType.Scorer);

    /// <summary>
    /// Comma-separated list of valid submitted staff type names.
    /// </summary>
    public const string ValidStaffTypeNames =
        StaffTypeDirector + ", " +
        StaffTypeChiefJudge + ", " +
        StaffTypeChiefJudgeSecondary + ", " +
        StaffTypeRawScoreJudge + ", " +
        StaffTypeScorer;

    /// <summary>
    /// Validation message used when a submitted staff type is invalid.
    /// </summary>
    public const string InvalidStaffTypeMessage = "Staff type must be one of: " + ValidStaffTypeNames;

    #endregion
}
