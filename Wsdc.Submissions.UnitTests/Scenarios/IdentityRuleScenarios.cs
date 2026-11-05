using Shouldly;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;

namespace Wsdc.Submissions.UnitTests.Scenarios;

/// <summary>
/// Competitor identity: when a WSDC ID is required, and how competitors sharing a name are
/// told apart.
/// </summary>
public class IdentityRuleScenarios : SubmissionScenario
{
    private static Event EventWithDivision(DivisionType type, Round prelims, Round finals) =>
        ScenarioParts.EventWith(
            ScenarioParts.Division(type, prelims, finals),
            ScenarioParts.CleanDivision());

    [Fact]
    public void SkillDivisionAtIntermediate_WithoutAWsdcId_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: a competitor with no WSDC ID in an Intermediate contest. Skill levels from
        //         Intermediate through Champions require one for every competitor
        //         →  PARTICIPANT_ID_REQUIRED_FOR_DIVISION
        prelims.Competitors[0].Participants[0].WsdcId = string.Empty;

        Validate(EventWithDivision(DivisionType.Intermediate, prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.ParticipantIdRequiredForDivision);
    }

    [Fact]
    public void NoviceDivision_WithoutAWsdcId_IsAccepted()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // A Novice competitor may have no WSDC ID: numbers are only assigned once a dancer
        // earns a point. A correlation ID keeps the entry identifiable.
        prelims.Competitors[0].Participants[0].WsdcId = string.Empty;
        prelims.Competitors[0].Participants[0].CorrelationId = "6b1f0a2c-first-time-competitor";

        Validate(EventWithDivision(DivisionType.Novice, prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldNotContain(ValidationErrorCodes.ParticipantIdRequiredForDivision);
    }

    [Fact]
    public void AgeBasedDivision_WithoutAWsdcId_IsAccepted()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // Juniors, Sophisticated and Masters are age-based and open to all skill levels, so a
        // WSDC ID is not required regardless of the competitor's experience.
        prelims.Competitors[0].Participants[0].WsdcId = string.Empty;
        prelims.Competitors[0].Participants[0].CorrelationId = "8c2e1b3d-junior-entry";

        Validate(EventWithDivision(DivisionType.Juniors, prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldNotContain(ValidationErrorCodes.ParticipantIdRequiredForDivision);
    }

    [Fact]
    public void TwoCompetitorsSharingANameWithNothingToTellThemApart_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);
        var leaders = prelims.Competitors
            .Where(c => c.Participants[0].Type == ParticipantType.Leader)
            .ToList();

        // DEFECT: two leaders called "Jamie Ambiguous", neither carrying a WSDC ID nor a
        //         correlation ID. Nothing distinguishes them, so the results cannot be
        //         attributed  →  PARTICIPANT_AMBIGUOUS_DUPLICATE_NAME
        foreach (var index in new[] { 0, 1 })
        {
            leaders[index].Participants[0].Name = "Jamie Ambiguous";
            leaders[index].Participants[0].WsdcId = string.Empty;
            leaders[index].Participants[0].CorrelationId = null;
        }

        Validate(EventWithDivision(DivisionType.Novice, prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.ParticipantAmbiguousDuplicateName);
    }

    [Fact]
    public void TwoCompetitorsSharingANameSeparatedByCorrelationId_IsAccepted()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);
        var leaders = prelims.Competitors
            .Where(c => c.Participants[0].Type == ParticipantType.Leader)
            .ToList();

        // Same name, but the scoring system supplied a distinct correlation ID for each, which
        // is exactly the fix the error message asks for.
        foreach (var (index, correlationId) in new[] { (0, "entry-a"), (1, "entry-b") })
        {
            leaders[index].Participants[0].Name = "Jamie Ambiguous";
            leaders[index].Participants[0].WsdcId = string.Empty;
            leaders[index].Participants[0].CorrelationId = correlationId;
        }

        Validate(EventWithDivision(DivisionType.Novice, prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldNotContain(ValidationErrorCodes.ParticipantAmbiguousDuplicateName);
    }

    [Fact]
    public void TwoCompetitorsSharingANameSeparatedByWsdcId_IsAccepted()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);
        var leaders = prelims.Competitors
            .Where(c => c.Participants[0].Type == ParticipantType.Leader)
            .ToList();

        // Two real dancers can share a name; their WSDC IDs keep them apart.
        leaders[0].Participants[0].Name = "Jamie Ambiguous";
        leaders[1].Participants[0].Name = "Jamie Ambiguous";

        Validate(EventWithDivision(DivisionType.Novice, prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldNotContain(ValidationErrorCodes.ParticipantAmbiguousDuplicateName);
    }

    [Fact]
    public void CompetitorName_ContainingDigits_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: a placeholder name carrying digits. Competitor names allow letters, marks,
        //         spaces, periods, apostrophes and hyphens only
        //         →  PARTICIPANT_NAME_INVALID_CHARACTERS
        prelims.Competitors[0].Participants[0].Name = "Competitor 001";

        Validate(EventWithDivision(DivisionType.Novice, prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.ParticipantNameInvalidCharacters);
    }

    [Fact]
    public void CompetitorWsdcId_LongerThanSixDigits_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: a seven-digit WSDC number. Registry IDs are at most six digits
        //         →  PARTICIPANT_ID_INVALID_FORMAT
        prelims.Competitors[0].Participants[0].WsdcId = "1234567";

        Validate(EventWithDivision(DivisionType.Novice, prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.ParticipantIdInvalidFormat);
    }
}
