using FluentValidation;
using Shouldly;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators;
using Wsdc.Submissions.Services.Validators.Constants;

namespace Wsdc.Submissions.UnitTests.Scenarios;

/// <summary>
/// Chart 6 round structure, sized by the tier of the division.
/// </summary>
/// <remarks>
/// Every finding here is a warning: the rules require tier violations to be flagged for WSDC
/// follow-up without preventing the results being submitted. Each scenario therefore asserts
/// that the submission still has no blocking errors.
/// </remarks>
public class TierRuleScenarios : SubmissionScenario
{
    /// <summary>
    /// Builds a submission whose first registry division has the supplied rounds. The second
    /// division is a clean Tier 2 contest, present only to satisfy the two-division minimum.
    /// </summary>
    private static ScenarioResult Validate(DivisionType type, params Round[] rounds)
    {
        return Validate(ScenarioParts.EventWith(
            ScenarioParts.Division(type, rounds),
            ScenarioParts.CleanDivision()));
    }

    [Fact]
    public void Tier1_WithEvenRoles_ShouldNotHoldAPrelim()
    {
        // Tier 1 is 5-10 per role. With the roles evenly matched there is nothing to cut down,
        // so Chart 6 allows a prelim only when the numbers are uneven.
        var result = Validate(
            DivisionType.Novice,
            // DEFECT: a prelim round held at Tier 1 with 8 leaders and 8 followers
            //         →  TIER_ROUND_PROHIBITED
            ScenarioParts.PrelimRound(leaders: 8, followers: 8),
            ScenarioParts.FinalsRound());

        result.WarningCodes.ShouldContain(ValidationErrorCodes.TierRoundProhibited);
        result.BlockingCodes.ShouldBeEmpty();
    }

    [Fact]
    public void Tier1_WithUnevenRoles_MayHoldAPrelim()
    {
        // 10 leaders against 6 followers: the prelim is permitted to even the roles out.
        var result = Validate(
            DivisionType.Novice,
            ScenarioParts.PrelimRound(leaders: 10, followers: 6),
            ScenarioParts.FinalsRound());

        result.WarningCodes.ShouldNotContain(ValidationErrorCodes.TierRoundProhibited);
        result.BlockingCodes.ShouldBeEmpty();
    }

    [Fact]
    public void Tier3_MustHoldAPrelim()
    {
        // Tier 3 is 20-39 per role, where Chart 6 makes a prelim mandatory.
        var result = Validate(
            DivisionType.Novice,
            // DEFECT: a Tier 3 division going straight to finals, with no prelim round
            //         →  TIER_ROUND_REQUIRED
            ScenarioParts.FinalsRound(couples: 25));

        result.WarningCodes.ShouldContain(ValidationErrorCodes.TierRoundRequired);
        result.BlockingCodes.ShouldBeEmpty();
    }

    [Fact]
    public void Tier3_ShouldNotHoldQuarters()
    {
        // Quarters only become permissible from Tier 4 upward.
        var result = Validate(
            DivisionType.Novice,
            ScenarioParts.PrelimRound(leaders: 25, followers: 25),
            // DEFECT: a quarter-final round held by a Tier 3 division
            //         →  TIER_ROUND_PROHIBITED
            ScenarioParts.PrelimRound(leaders: 12, followers: 12, type: RoundType.Quarters),
            ScenarioParts.FinalsRound());

        result.WarningCodes.ShouldContain(ValidationErrorCodes.TierRoundProhibited);
        result.BlockingCodes.ShouldBeEmpty();
    }

    [Fact]
    public void Tier4_MustHoldSemis()
    {
        // Tier 4 is 40-79 per role and requires prelims, semis and finals.
        var result = Validate(
            DivisionType.Novice,
            // DEFECT: 60 per role puts this at Tier 4, which requires a semi-final round,
            //         and none is held  →  TIER_ROUND_REQUIRED
            ScenarioParts.PrelimRound(leaders: 60, followers: 60),
            ScenarioParts.FinalsRound());

        result.WarningCodes.ShouldContain(ValidationErrorCodes.TierRoundRequired);
        result.BlockingCodes.ShouldBeEmpty();
    }

    [Fact]
    public void Tier4_JustOverTheBoundary_MayWaiveARound()
    {
        // A registry event may waive a round when the largest role is no more than 10% over the
        // previous tier's maximum, for planning stability. Tier 3 tops out at 39, and
        // 39 x 1.10 rounds to 43, so a 43-follower contest may still run prelims and finals only.
        var result = Validate(
            DivisionType.Novice,
            ScenarioParts.PrelimRound(leaders: 38, followers: 43),
            ScenarioParts.FinalsRound());

        result.WarningCodes.ShouldNotContain(ValidationErrorCodes.TierRoundRequired);
        result.BlockingCodes.ShouldBeEmpty();
    }

    [Fact]
    public void Tier4_BeyondTheAllowance_MustHoldSemis()
    {
        // 44 followers is past the rounded 10% allowance, so the Tier 4 structure applies.
        var result = Validate(
            DivisionType.Novice,
            // DEFECT: 44 followers exceeds the waiver threshold of 43, so a semi-final is
            //         required and none is held  →  TIER_ROUND_REQUIRED
            ScenarioParts.PrelimRound(leaders: 38, followers: 44),
            ScenarioParts.FinalsRound());

        result.WarningCodes.ShouldContain(ValidationErrorCodes.TierRoundRequired);
        result.BlockingCodes.ShouldBeEmpty();
    }

    [Fact]
    public void HigherRoleTier_GovernsTheRoundStructure()
    {
        // Leaders sit in Tier 2 (11-19) and followers in Tier 3 (20-39). Where the roles fall
        // in different tiers, the higher one determines the number of rounds. Tier 3 requires a
        // prelim, so opening at semis leaves that requirement unmet.
        var result = Validate(
            DivisionType.Novice,
            // DEFECT: 15 leaders (Tier 2) with 30 followers (Tier 3), opening straight at
            //         semis with no prelim round. The higher tier governs, and Tier 3
            //         requires a prelim  →  TIER_ROUND_REQUIRED
            ScenarioParts.PrelimRound(leaders: 15, followers: 30, type: RoundType.Semis),
            ScenarioParts.FinalsRound());

        result.WarningCodes.ShouldContain(ValidationErrorCodes.TierRoundRequired);
        result.BlockingCodes.ShouldBeEmpty();
    }
}
