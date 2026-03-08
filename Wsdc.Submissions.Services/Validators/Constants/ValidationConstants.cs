using Wsdc.Submissions.Models.Enums;

namespace Wsdc.Submissions.Services.Validators.Constants;

/// <summary>
/// Constants for validation operations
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

    /// <summary>
    /// Maximum length for name fields in submitted models.
    /// </summary>
    public const int MaxNameLength = 255;

    /// <summary>
    /// Maximum length for event venue and location-related text fields.
    /// </summary>
    public const int MaxLocationLength = 512;

    /// <summary>
    /// Maximum length for identifier fields such as event IDs and WSDC IDs.
    /// </summary>
    public const int MaxIdLength = 20;

    /// <summary>
    /// Maximum length for score fields (Judge.Score)
    /// </summary>
    public const int MaxScoreLength = 10;

    /// <summary>
    /// Maximum length for email fields (RFC 5321 standard)
    /// </summary>
    public const int MaxEmailLength = 254;

    /// <summary>
    /// Maximum length for phone fields (international with formatting)
    /// </summary>
    public const int MaxPhoneLength = 30;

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

    /// <summary>
    /// Validation message used when an event is missing a chief judge.
    /// </summary>
    public const string MissingChiefJudgeMessage = "Event must have at least one " + StaffTypeChiefJudge;

    #endregion
}

