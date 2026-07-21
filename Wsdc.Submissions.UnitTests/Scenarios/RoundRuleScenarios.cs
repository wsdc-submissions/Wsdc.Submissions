using Shouldly;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;

namespace Wsdc.Submissions.UnitTests.Scenarios;

/// <summary>
/// Division and round structure: how many rounds a division holds, in what order, and how many
/// competitors each round carries.
/// </summary>
public class RoundRuleScenarios : SubmissionScenario
{
    [Fact]
    public void Division_WithNoFinalsRound_IsRejected()
    {
        var @event = ScenarioParts.EventWith(
            ScenarioParts.Division(
                DivisionType.Novice,
                // DEFECT: the division stops after prelims. Chart 6 requires a final round at
                //         every tier  →  ROUNDS_MISSING_FINALS
                ScenarioParts.PrelimRound(leaders: 11, followers: 11)),
            ScenarioParts.CleanDivision());

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.RoundsMissingFinals);
    }

    [Fact]
    public void Division_WithRoundsOutOfOrder_IsRejected()
    {
        var @event = ScenarioParts.EventWith(
            ScenarioParts.Division(
                DivisionType.Novice,
                // DEFECT: finals submitted ahead of the prelim they fed from
                //         →  ROUNDS_OUT_OF_ORDER
                ScenarioParts.FinalsRound(),
                ScenarioParts.PrelimRound(leaders: 11, followers: 11)),
            ScenarioParts.CleanDivision());

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.RoundsOutOfOrder);
    }

    [Fact]
    public void Division_HoldingTheSameRoundTypeTwice_IsRejected()
    {
        var @event = ScenarioParts.EventWith(
            ScenarioParts.Division(
                DivisionType.Novice,
                ScenarioParts.PrelimRound(leaders: 11, followers: 11),
                // DEFECT: a second Prelims round in the same division
                //         →  ROUNDS_DUPLICATE_TYPE
                ScenarioParts.PrelimRound(leaders: 11, followers: 11),
                ScenarioParts.FinalsRound()),
            ScenarioParts.CleanDivision());

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.RoundsDuplicateType);
    }

    [Fact]
    public void Division_WithAllFourRoundsInOrder_IsAccepted()
    {
        // Prelims, quarters, semis and finals is the maximum permitted structure.
        var @event = ScenarioParts.EventWith(
            ScenarioParts.Division(
                DivisionType.Novice,
                ScenarioParts.PrelimRound(leaders: 90, followers: 90),
                ScenarioParts.PrelimRound(leaders: 40, followers: 40, type: RoundType.Quarters),
                ScenarioParts.PrelimRound(leaders: 20, followers: 20, type: RoundType.Semis),
                ScenarioParts.FinalsRound()),
            ScenarioParts.CleanDivision());

        var result = Validate(@event);

        result.BlockingCodes.ShouldBeEmpty(result.Report);
        result.WarningCodes.ShouldBeEmpty(result.Report);
    }

    [Fact]
    public void PrelimRound_WithFewerThanTenEntries_IsRejected()
    {
        var @event = ScenarioParts.EventWith(
            ScenarioParts.Division(
                DivisionType.Novice,
                // DEFECT: eight entries in the prelim. A preliminary round carries one entry
                //         per dancer and needs at least ten  →  COMPETITORS_TOO_FEW
                ScenarioParts.PrelimRound(leaders: 4, followers: 4),
                ScenarioParts.FinalsRound()),
            ScenarioParts.CleanDivision());

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.CompetitorsTooFew);
    }

    [Fact]
    public void PrelimRound_WithFewerThanFiveInOneRole_IsRejected()
    {
        var @event = ScenarioParts.EventWith(
            ScenarioParts.Division(
                DivisionType.Novice,
                // DEFECT: twelve entries overall, but only three followers. Each role needs
                //         at least five  →  COMPETITORS_TOO_FEW_PER_ROLE
                ScenarioParts.PrelimRound(leaders: 9, followers: 3),
                ScenarioParts.FinalsRound()),
            ScenarioParts.CleanDivision());

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.CompetitorsTooFewPerRole);
    }

    [Fact]
    public void FinalsRound_WithFewerThanFiveCouples_IsRejected()
    {
        var @event = ScenarioParts.EventWith(
            ScenarioParts.Division(
                DivisionType.Novice,
                ScenarioParts.PrelimRound(leaders: 11, followers: 11),
                // DEFECT: four couples in the final. Points require five unique leaders and
                //         five unique followers in finals  →  COMPETITORS_TOO_FEW
                ScenarioParts.FinalsRound(couples: 4)),
            ScenarioParts.CleanDivision());

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.CompetitorsTooFew);
    }
}
