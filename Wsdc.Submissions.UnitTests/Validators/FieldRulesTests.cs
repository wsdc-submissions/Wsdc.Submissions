using Shouldly;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators;
using Wsdc.Submissions.Services.Validators.Constants;
using Wsdc.Submissions.UnitTests.Scenarios;

namespace Wsdc.Submissions.UnitTests.Validators;

/// <summary>
/// Per-field formats from the Field Validation Rules table: identifiers, names, contact
/// details, correlation IDs and boundary lengths.
/// </summary>
/// <remarks>
/// These are table-driven because each rule has many near-identical accepted and rejected
/// values. Structural and business rules are covered by the scenario suites instead, where a
/// whole submission is spelled out around a single marked defect.
/// </remarks>
public class FieldRulesTests : SubmissionScenario
{
    private readonly StaffValidator _staffValidator = new();
    private readonly ParticipantValidator _participantValidator = new();
    private readonly ScoringEntryValidator _scoringEntryValidator = new();

    private IReadOnlyList<string> StaffCodes(Action<Staff> mutate)
    {
        var staff = ScenarioParts.StaffMember();
        mutate(staff);

        return _staffValidator.Validate(staff).Errors.Select(e => e.ErrorCode).ToList();
    }

    private IReadOnlyList<string> ParticipantCodes(Action<Participant> mutate)
    {
        var participant = ScenarioParts.Dancer(ParticipantType.Leader, 0);
        mutate(participant);

        return _participantValidator.Validate(participant).Errors.Select(e => e.ErrorCode).ToList();
    }

    private IReadOnlyList<string> ScoringEntryCodes(Action<ScoringEntry> mutate)
    {
        var entry = ScenarioParts.PanelPlusChiefJudge("10")[0];
        mutate(entry);

        return _scoringEntryValidator.Validate(entry).Errors.Select(e => e.ErrorCode).ToList();
    }

    /// <summary>
    /// Runs the full validators over an otherwise valid event with one field changed.
    /// </summary>
    private static IReadOnlyList<string> EventCodes(Action<Event> mutate)
    {
        var @event = ScenarioParts.EventWith(
            ScenarioParts.CleanDivision(DivisionType.Newcomer),
            ScenarioParts.CleanDivision(DivisionType.Novice));

        mutate(@event);

        return Validate(@event).BlockingCodes;
    }

    #region WSDC identifiers

    [Theory]
    [InlineData("1")]
    [InlineData("123456")]
    public void WsdcId_WithUpToSixDigits_IsAccepted(string id)
    {
        StaffCodes(s => s.WsdcId = id).ShouldNotContain(ValidationErrorCodes.StaffIdInvalidFormat);
        ParticipantCodes(p => p.WsdcId = id).ShouldNotContain(ValidationErrorCodes.ParticipantIdInvalidFormat);
        ScoringEntryCodes(e => e.JudgeWsdcId = id).ShouldNotContain(ValidationErrorCodes.JudgeIdInvalidFormat);
    }

    [Theory]
    [InlineData("1234567")]  // seven digits
    [InlineData("12a456")]
    [InlineData("-1")]
    [InlineData("NONE")]
    public void WsdcId_WhenNotUpToSixDigits_IsRejected(string id)
    {
        StaffCodes(s => s.WsdcId = id).ShouldContain(ValidationErrorCodes.StaffIdInvalidFormat);
        ParticipantCodes(p => p.WsdcId = id).ShouldContain(ValidationErrorCodes.ParticipantIdInvalidFormat);
        ScoringEntryCodes(e => e.JudgeWsdcId = id).ShouldContain(ValidationErrorCodes.JudgeIdInvalidFormat);
    }

    [Fact]
    public void WsdcId_WhenBlank_IsAcceptedBecauseTheFieldIsOptional()
    {
        StaffCodes(s => s.WsdcId = string.Empty).ShouldNotContain(ValidationErrorCodes.StaffIdInvalidFormat);
        ParticipantCodes(p => p.WsdcId = string.Empty).ShouldNotContain(ValidationErrorCodes.ParticipantIdInvalidFormat);
        ScoringEntryCodes(e => e.JudgeWsdcId = string.Empty).ShouldNotContain(ValidationErrorCodes.JudgeIdInvalidFormat);
    }

    #endregion

    #region Person names

    [Theory]
    [InlineData("Mary O'Brien")]
    [InlineData("Jean-Luc Picard")]
    [InlineData("J. R. Smith")]
    [InlineData("Renée Zellweger")]
    [InlineData("Björk Guðmundsdóttir")]
    public void ParticipantName_WithLettersMarksAndCommonPunctuation_IsAccepted(string name)
    {
        ParticipantCodes(p => p.Name = name).ShouldNotContain(ValidationErrorCodes.ParticipantNameInvalidCharacters);
    }

    [Theory]
    [InlineData("First001 Last001")]  // digits are not permitted in person names
    [InlineData("Dancer #4")]
    [InlineData("A_B")]
    public void ParticipantName_WithUnsupportedCharacters_IsRejected(string name)
    {
        ParticipantCodes(p => p.Name = name).ShouldContain(ValidationErrorCodes.ParticipantNameInvalidCharacters);
    }

    [Fact]
    public void ParticipantName_WhenMissing_IsRejected()
    {
        ParticipantCodes(p => p.Name = string.Empty).ShouldContain(ValidationErrorCodes.ParticipantNameRequired);
    }

    [Fact]
    public void ParticipantName_AtMaximumLength_IsAccepted()
    {
        ParticipantCodes(p => p.Name = new string('a', ValidationConstants.MaxPersonNameLength))
            .ShouldNotContain(ValidationErrorCodes.ParticipantNameTooLong);
    }

    [Fact]
    public void ParticipantName_OverMaximumLength_IsRejected()
    {
        ParticipantCodes(p => p.Name = new string('a', ValidationConstants.MaxPersonNameLength + 1))
            .ShouldContain(ValidationErrorCodes.ParticipantNameTooLong);
    }

    [Fact]
    public void StaffName_MayContainDigits()
    {
        // Staff names use the broader general-text class, unlike participant and judge names.
        StaffCodes(s => s.Name = "Scorer 2").ShouldNotContain(ValidationErrorCodes.StaffNameInvalidCharacters);
    }

    [Fact]
    public void JudgeName_WhenMissing_IsRejected()
    {
        ScoringEntryCodes(e => e.JudgeName = string.Empty).ShouldContain(ValidationErrorCodes.JudgeNameRequired);
    }

    #endregion

    #region Contact details

    [Theory]
    [InlineData("chief@example.com")]
    [InlineData("first.last+tag@sub.example.co.uk")]
    public void StaffEmail_WhenValid_IsAccepted(string email)
    {
        StaffCodes(s => s.Email = email).ShouldNotContain(ValidationErrorCodes.StaffEmailInvalid);
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("missing@domain@example.com")]
    public void StaffEmail_WhenMalformed_IsRejected(string email)
    {
        StaffCodes(s => s.Email = email).ShouldContain(ValidationErrorCodes.StaffEmailInvalid);
    }

    [Fact]
    public void StaffEmail_WhenBlank_IsAcceptedBecauseTheFieldIsOptional()
    {
        StaffCodes(s => s.Email = string.Empty).ShouldNotContain(ValidationErrorCodes.StaffEmailInvalid);
    }

    [Theory]
    [InlineData("+15555550100")]
    [InlineData("5555550100")]
    public void StaffPhone_InInternationalFormat_IsAccepted(string phone)
    {
        StaffCodes(s => s.Phone = phone).ShouldNotContain(ValidationErrorCodes.StaffPhoneInvalid);
    }

    [Theory]
    [InlineData("555-555-0100")]  // separators are not permitted
    [InlineData("(555) 5550100")]
    [InlineData("12345")]         // fewer than seven digits
    public void StaffPhone_WhenNotInInternationalFormat_IsRejected(string phone)
    {
        StaffCodes(s => s.Phone = phone).ShouldContain(ValidationErrorCodes.StaffPhoneInvalid);
    }

    #endregion

    #region Correlation identifiers

    [Fact]
    public void CorrelationId_WhenNull_IsAcceptedBecauseTheFieldIsOptional()
    {
        ParticipantCodes(p => p.CorrelationId = null)
            .ShouldNotContain(ValidationErrorCodes.ParticipantCorrelationIdInvalidCharacters);
    }

    [Fact]
    public void CorrelationId_WithAGuid_IsAccepted()
    {
        ParticipantCodes(p => p.CorrelationId = Guid.NewGuid().ToString())
            .ShouldNotContain(ValidationErrorCodes.ParticipantCorrelationIdInvalidCharacters);
    }

    [Fact]
    public void CorrelationId_OverMaximumLength_IsRejected()
    {
        ParticipantCodes(p => p.CorrelationId = new string('a', ValidationConstants.MaxCorrelationIdLength + 1))
            .ShouldContain(ValidationErrorCodes.ParticipantCorrelationIdTooLong);
    }

    #endregion

    #region Enum values

    [Fact]
    public void StaffType_WhenUndefined_IsRejected()
    {
        StaffCodes(s => s.Type = StaffType.Undefined).ShouldContain(ValidationErrorCodes.StaffTypeInvalid);
    }

    [Fact]
    public void ParticipantType_WhenUndefined_IsRejected()
    {
        ParticipantCodes(p => p.Type = ParticipantType.Undefined).ShouldContain(ValidationErrorCodes.ParticipantTypeInvalid);
    }

    [Fact]
    public void JudgeType_WhenUndefined_IsRejected()
    {
        ScoringEntryCodes(e => e.JudgeType = JudgeType.Undefined).ShouldContain(ValidationErrorCodes.JudgeTypeInvalid);
    }

    [Fact]
    public void Score_WhenMissing_IsRejected()
    {
        ScoringEntryCodes(e => e.Score = string.Empty).ShouldContain(ValidationErrorCodes.JudgeScoreRequired);
    }

    [Fact]
    public void Violation_OverMaximumLength_IsRejected()
    {
        ScoringEntryCodes(e => e.Violation = new string('a', ValidationConstants.MaxViolationLength + 1))
            .ShouldContain(ValidationErrorCodes.ViolationTooLong);
    }

    #endregion

    #region Event key

    [Theory]
    [InlineData("not-a-key")]
    [InlineData("3f2504e0-4f89-11d3-9a0c-0305e82c3301")]           // missing the year and month
    [InlineData("3f2504e0-4f89-11d3-9a0c-0305e82c3301_2025")]      // year only
    [InlineData("3f2504e0-4f89-11d3-9a0c-0305e82c3301_202513")]    // month 13
    [InlineData("3f2504e0-4f89-11d3-9a0c-0305e82c3301_202500")]    // month 00
    [InlineData("zzzzzzzz-4f89-11d3-9a0c-0305e82c3301_202505")]    // not hexadecimal
    public void EventKey_WhenMalformed_IsRejected(string id)
    {
        EventCodes(e => e.Id = id).ShouldContain(ValidationErrorCodes.EventIdInvalidFormat);
    }

    [Theory]
    [InlineData("3f2504e0-4f89-11d3-9a0c-0305e82c3301_202501")]
    [InlineData("3f2504e0-4f89-11d3-9a0c-0305e82c3301_202512")]
    public void EventKey_WhenWellFormed_IsAccepted(string id)
    {
        EventCodes(e => e.Id = id).ShouldNotContain(ValidationErrorCodes.EventIdInvalidFormat);
    }

    #endregion

    #region Event and venue text

    [Fact]
    public void EventName_AtMaximumLength_IsAccepted()
    {
        EventCodes(e => e.EventName = new string('a', ValidationConstants.MaxEventNameLength))
            .ShouldNotContain(ValidationErrorCodes.EventNameTooLong);
    }

    [Fact]
    public void EventName_OverMaximumLength_IsRejected()
    {
        EventCodes(e => e.EventName = new string('a', ValidationConstants.MaxEventNameLength + 1))
            .ShouldContain(ValidationErrorCodes.EventNameTooLong);
    }

    [Theory]
    [InlineData("USA")]  // alpha-3, not alpha-2
    [InlineData("us")]   // lower case
    [InlineData("ZZ")]   // not an assigned code
    [InlineData("1")]
    public void VenueCountry_WhenNotIsoAlpha2_IsRejected(string country)
    {
        EventCodes(e => e.VenueCountry = country).ShouldContain(ValidationErrorCodes.VenueCountryInvalid);
    }

    [Theory]
    [InlineData("US")]
    [InlineData("CA")]
    [InlineData("GB")]
    [InlineData("JP")]
    public void VenueCountry_WithValidIsoAlpha2_IsAccepted(string country)
    {
        EventCodes(e => e.VenueCountry = country).ShouldNotContain(ValidationErrorCodes.VenueCountryInvalid);
    }

    [Fact]
    public void NonRegistryDivisionLabel_WithUnsupportedCharacters_IsRejected()
    {
        EventCodes(e => e.DivisionsNonRegistry = ["Open / Strictly"])
            .ShouldContain(ValidationErrorCodes.DivisionLabelInvalidCharacters);
    }

    [Fact]
    public void NonRegistryDivisions_WhenEmpty_AreAccepted()
    {
        EventCodes(e => e.DivisionsNonRegistry = [])
            .ShouldNotContain(ValidationErrorCodes.DivisionLabelInvalidCharacters);
    }

    #endregion
}
