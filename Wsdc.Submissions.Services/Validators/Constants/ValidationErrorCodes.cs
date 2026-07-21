namespace Wsdc.Submissions.Services.Validators.Constants;

/// <summary>
/// Machine-readable error codes emitted by the submission validators. Codes are part of the
/// API contract: clients branch on them, so treat changes here as breaking.
/// </summary>
public static class ValidationErrorCodes
{
    #region Event

    public const string EventRequired = "EVENT_REQUIRED";
    public const string EventIdRequired = "EVENT_ID_REQUIRED";
    public const string EventIdInvalidFormat = "EVENT_ID_INVALID_FORMAT";
    public const string EventNameRequired = "EVENT_NAME_REQUIRED";
    public const string EventNameTooLong = "EVENT_NAME_TOO_LONG";
    public const string EventNameInvalidCharacters = "EVENT_NAME_INVALID_CHARACTERS";
    public const string EventStartDateRequired = "EVENT_START_DATE_REQUIRED";
    public const string EventEndDateRequired = "EVENT_END_DATE_REQUIRED";
    public const string EventInvalidDateRange = "EVENT_INVALID_DATE_RANGE";

    #endregion

    #region Venue

    public const string VenueNameRequired = "VENUE_NAME_REQUIRED";
    public const string VenueNameTooLong = "VENUE_NAME_TOO_LONG";
    public const string VenueNameInvalidCharacters = "VENUE_NAME_INVALID_CHARACTERS";
    public const string VenueAddress1Required = "VENUE_ADDRESS1_REQUIRED";
    public const string VenueAddress1TooLong = "VENUE_ADDRESS1_TOO_LONG";
    public const string VenueAddress1InvalidCharacters = "VENUE_ADDRESS1_INVALID_CHARACTERS";
    public const string VenueAddress2TooLong = "VENUE_ADDRESS2_TOO_LONG";
    public const string VenueAddress2InvalidCharacters = "VENUE_ADDRESS2_INVALID_CHARACTERS";
    public const string VenueCityRequired = "VENUE_CITY_REQUIRED";
    public const string VenueCityTooLong = "VENUE_CITY_TOO_LONG";
    public const string VenueCityInvalidCharacters = "VENUE_CITY_INVALID_CHARACTERS";
    public const string VenueStateOrProvinceTooLong = "VENUE_STATE_OR_PROVINCE_TOO_LONG";
    public const string VenueStateOrProvinceInvalidCharacters = "VENUE_STATE_OR_PROVINCE_INVALID_CHARACTERS";
    public const string VenuePostalCodeRequired = "VENUE_POSTAL_CODE_REQUIRED";
    public const string VenuePostalCodeTooLong = "VENUE_POSTAL_CODE_TOO_LONG";
    public const string VenuePostalCodeInvalidCharacters = "VENUE_POSTAL_CODE_INVALID_CHARACTERS";
    public const string VenueCountryRequired = "VENUE_COUNTRY_REQUIRED";
    public const string VenueCountryInvalid = "VENUE_COUNTRY_INVALID";

    #endregion

    #region Staff

    public const string StaffRequired = "STAFF_REQUIRED";
    public const string StaffMissingDirector = "STAFF_MISSING_DIRECTOR";
    public const string StaffMissingChiefJudge = "STAFF_MISSING_CHIEF_JUDGE";
    public const string StaffMissingScorer = "STAFF_MISSING_SCORER";
    public const string StaffIdInvalidFormat = "STAFF_ID_INVALID_FORMAT";
    public const string StaffTypeInvalid = "STAFF_TYPE_INVALID";
    public const string StaffNameRequired = "STAFF_NAME_REQUIRED";
    public const string StaffNameTooLong = "STAFF_NAME_TOO_LONG";
    public const string StaffNameInvalidCharacters = "STAFF_NAME_INVALID_CHARACTERS";
    public const string StaffEmailInvalid = "STAFF_EMAIL_INVALID";
    public const string StaffEmailTooLong = "STAFF_EMAIL_TOO_LONG";
    public const string StaffPhoneInvalid = "STAFF_PHONE_INVALID";
    public const string StaffCorrelationIdTooLong = "STAFF_CORRELATION_ID_TOO_LONG";
    public const string StaffCorrelationIdInvalidCharacters = "STAFF_CORRELATION_ID_INVALID_CHARACTERS";

    #endregion

    #region Divisions

    public const string DivisionsRequired = "DIVISIONS_REQUIRED";
    public const string DivisionsTooFew = "DIVISIONS_TOO_FEW";
    public const string DivisionsTooMany = "DIVISIONS_TOO_MANY";
    public const string DivisionsDuplicateType = "DIVISIONS_DUPLICATE_TYPE";
    public const string DivisionTypeInvalid = "DIVISION_TYPE_INVALID";
    public const string DivisionLabelTooLong = "DIVISION_LABEL_TOO_LONG";
    public const string DivisionLabelInvalidCharacters = "DIVISION_LABEL_INVALID_CHARACTERS";

    #endregion

    #region Rounds

    public const string RoundsRequired = "ROUNDS_REQUIRED";
    public const string RoundsTooFew = "ROUNDS_TOO_FEW";
    public const string RoundsTooMany = "ROUNDS_TOO_MANY";
    public const string RoundsDuplicateType = "ROUNDS_DUPLICATE_TYPE";
    public const string RoundsOutOfOrder = "ROUNDS_OUT_OF_ORDER";
    public const string RoundsMissingFinals = "ROUNDS_MISSING_FINALS";
    public const string RoundTypeInvalid = "ROUND_TYPE_INVALID";
    public const string ScoreCaptureTypeInvalid = "SCORE_CAPTURE_TYPE_INVALID";

    #endregion

    #region Competitors

    public const string CompetitorsRequired = "COMPETITORS_REQUIRED";
    public const string CompetitorsTooFew = "COMPETITORS_TOO_FEW";
    public const string CompetitorsTooFewPerRole = "COMPETITORS_TOO_FEW_PER_ROLE";
    public const string CompetitorRankInvalid = "COMPETITOR_RANK_INVALID";
    public const string CompetitorRankDuplicate = "COMPETITOR_RANK_DUPLICATE";
    public const string CallbackRequired = "CALLBACK_REQUIRED";
    public const string CallbackNotAllowed = "CALLBACK_NOT_ALLOWED";
    public const string CallbackInvalid = "CALLBACK_INVALID";
    public const string AlternatesTooMany = "ALTERNATES_TOO_MANY";
    public const string AlternatesDuplicateRank = "ALTERNATES_DUPLICATE_RANK";

    #endregion

    #region Participants

    public const string ParticipantsRequired = "PARTICIPANTS_REQUIRED";
    public const string ParticipantsTooFew = "PARTICIPANTS_TOO_FEW";
    public const string ParticipantsTooMany = "PARTICIPANTS_TOO_MANY";
    public const string ParticipantIdInvalidFormat = "PARTICIPANT_ID_INVALID_FORMAT";
    public const string ParticipantIdRequiredForDivision = "PARTICIPANT_ID_REQUIRED_FOR_DIVISION";
    public const string ParticipantTypeInvalid = "PARTICIPANT_TYPE_INVALID";
    public const string ParticipantNameRequired = "PARTICIPANT_NAME_REQUIRED";
    public const string ParticipantNameTooLong = "PARTICIPANT_NAME_TOO_LONG";
    public const string ParticipantNameInvalidCharacters = "PARTICIPANT_NAME_INVALID_CHARACTERS";
    public const string ParticipantCorrelationIdTooLong = "PARTICIPANT_CORRELATION_ID_TOO_LONG";
    public const string ParticipantCorrelationIdInvalidCharacters = "PARTICIPANT_CORRELATION_ID_INVALID_CHARACTERS";
    public const string ParticipantDuplicateId = "PARTICIPANT_DUPLICATE_ID";
    public const string ParticipantAmbiguousDuplicateName = "PARTICIPANT_AMBIGUOUS_DUPLICATE_NAME";
    public const string PrelimRequiresSingleParticipant = "PRELIM_REQUIRES_SINGLE_PARTICIPANT";
    public const string FinalsRequiresTwoParticipants = "FINALS_REQUIRES_TWO_PARTICIPANTS";
    public const string FinalsMissingLeader = "FINALS_MISSING_LEADER";
    public const string FinalsMissingFollower = "FINALS_MISSING_FOLLOWER";

    #endregion

    #region Scoring Entries

    public const string ScoringEntriesRequired = "SCORING_ENTRIES_REQUIRED";
    public const string ScoringEntriesTooFew = "SCORING_ENTRIES_TOO_FEW";
    public const string ScoringEntriesTooMany = "SCORING_ENTRIES_TOO_MANY";
    public const string JudgeIdInvalidFormat = "JUDGE_ID_INVALID_FORMAT";
    public const string JudgeNameRequired = "JUDGE_NAME_REQUIRED";
    public const string JudgeNameTooLong = "JUDGE_NAME_TOO_LONG";
    public const string JudgeNameInvalidCharacters = "JUDGE_NAME_INVALID_CHARACTERS";
    public const string JudgeTypeInvalid = "JUDGE_TYPE_INVALID";
    public const string JudgeDuplicateId = "JUDGE_DUPLICATE_ID";
    public const string JudgeScoreRequired = "JUDGE_SCORE_REQUIRED";
    public const string JudgeScoreTooLong = "JUDGE_SCORE_TOO_LONG";
    public const string PrelimScoreInvalid = "PRELIM_SCORE_INVALID";
    public const string FinalsScoreInvalid = "FINALS_SCORE_INVALID";
    public const string ViolationTooLong = "VIOLATION_TOO_LONG";
    public const string JudgeCorrelationIdTooLong = "JUDGE_CORRELATION_ID_TOO_LONG";
    public const string JudgeCorrelationIdInvalidCharacters = "JUDGE_CORRELATION_ID_INVALID_CHARACTERS";
    public const string ChiefJudgeMissing = "CHIEF_JUDGE_MISSING";
    public const string ChiefJudgeMultiple = "CHIEF_JUDGE_MULTIPLE";
    public const string RawScoreJudgeRoleConflict = "RAW_SCORE_JUDGE_ROLE_CONFLICT";

    #endregion

    #region Warnings

    public const string TierRoundRequired = "TIER_ROUND_REQUIRED";
    public const string TierRoundProhibited = "TIER_ROUND_PROHIBITED";
    public const string EventDetailsMismatch = "EVENT_DETAILS_MISMATCH";

    #endregion
}
