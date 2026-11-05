using Shouldly;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;

namespace Wsdc.Submissions.UnitTests.Scenarios;

/// <summary>
/// Competitor-level rules: the shape of an entry, callbacks, alternates and ranks.
/// </summary>
public class CompetitorRuleScenarios : SubmissionScenario
{
    /// <summary>
    /// Wraps a prelim round and a finals round into a valid two-division submission, so a
    /// scenario only has to show the round holding its defect.
    /// </summary>
    private static Event EventWithRounds(Round prelims, Round finals) =>
        ScenarioParts.EventWith(
            ScenarioParts.Division(DivisionType.Novice, prelims, finals),
            ScenarioParts.CleanDivision());

    [Fact]
    public void PrelimEntry_HoldingACouple_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: a prelim entry given both a leader and a follower. Prelims are danced with
        //         rotating partners, so an entry is a single dancer
        //         →  PRELIM_REQUIRES_SINGLE_PARTICIPANT
        prelims.Competitors[0].Participants =
        [
            ScenarioParts.Dancer(ParticipantType.Leader, 0),
            ScenarioParts.Dancer(ParticipantType.Follower, 0)
        ];

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.PrelimRequiresSingleParticipant);
    }

    [Fact]
    public void FinalsEntry_WithTwoLeaders_IsRejected()
    {
        var finals = ScenarioParts.FinalsRound();

        finals.Competitors[0].Participants =
        [
            ScenarioParts.Dancer(ParticipantType.Leader, 0),
            // DEFECT: a second leader where the follower should be. A finals entry is one
            //         leader and one follower  →  FINALS_MISSING_FOLLOWER
            ScenarioParts.Dancer(ParticipantType.Leader, 1)
        ];

        Validate(EventWithRounds(ScenarioParts.PrelimRound(leaders: 11, followers: 11), finals))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.FinalsMissingFollower);
    }

    [Fact]
    public void PrelimEntry_WithNoCallback_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: no callback designation on a prelim entry. Every prelim competitor is
        //         either promoted, not promoted, or an alternate  →  CALLBACK_REQUIRED
        prelims.Competitors[0].Callback = null;

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.CallbackRequired);
    }

    [Fact]
    public void FinalsEntry_CarryingACallback_IsRejected()
    {
        var finals = ScenarioParts.FinalsRound();

        // DEFECT: a callback on a finals entry. Callbacks belong to preliminary rounds; the
        //         final is scored by placement  →  CALLBACK_NOT_ALLOWED
        finals.Competitors[0].Callback = "y";

        Validate(EventWithRounds(ScenarioParts.PrelimRound(leaders: 11, followers: 11), finals))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.CallbackNotAllowed);
    }

    [Fact]
    public void PrelimEntry_WithAnUnrecognisedCallback_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: "maybe" is not a callback value. Accepted values are p/P/PROMOTED, y/Y/
        //         yes/YES, n/N/no/NO, and A1-A3  →  CALLBACK_INVALID
        prelims.Competitors[0].Callback = "maybe";

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.CallbackInvalid);
    }

    [Fact]
    public void PrelimRound_WithAFourthAlternateInARole_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);
        var leaders = prelims.Competitors
            .Where(c => c.Participants[0].Type == ParticipantType.Leader)
            .ToList();

        leaders[0].Callback = "A1";
        leaders[1].Callback = "A2";
        leaders[2].Callback = "A3";
        // DEFECT: a fourth alternate among the leaders. Scoring systems use at most three
        //         levels of alternate per role  →  ALTERNATES_TOO_MANY
        leaders[3].Callback = "A1";

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.AlternatesTooMany);
    }

    [Fact]
    public void PrelimRound_WithRepeatedAlternateRanks_IsAccepted()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);
        var leaders = prelims.Competitors
            .Where(c => c.Participants[0].Type == ParticipantType.Leader)
            .ToList();

        // Two Alt 1s and an Alt 2: the Chief Judge may ask for more than one of a given
        // alternate level, so repeating a rank is legitimate.
        leaders[0].Callback = "A1";
        leaders[1].Callback = "A1";
        leaders[2].Callback = "A2";

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldNotContain(ValidationErrorCodes.AlternatesTooMany);
    }

    [Fact]
    public void FinalsRound_WithTwoCompetitorsAtTheSameRank_IsRejected()
    {
        var finals = ScenarioParts.FinalsRound();

        // DEFECT: two couples both placed 1st. Relative placement produces a strict ordering,
        //         so every finals rank is distinct  →  COMPETITOR_RANK_DUPLICATE
        finals.Competitors[1].Rank = finals.Competitors[0].Rank;

        Validate(EventWithRounds(ScenarioParts.PrelimRound(leaders: 11, followers: 11), finals))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.CompetitorRankDuplicate);
    }

    [Fact]
    public void PrelimRound_WithTwoLeadersAtTheSameRank_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);
        var leaders = prelims.Competitors
            .Where(c => c.Participants[0].Type == ParticipantType.Leader)
            .ToList();

        // DEFECT: two leaders sharing a rank. Ranks are unique within a role
        //         →  COMPETITOR_RANK_DUPLICATE
        leaders[1].Rank = leaders[0].Rank;

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.CompetitorRankDuplicate);
    }

    [Fact]
    public void PrelimRound_WhereBothRolesStartAtRankOne_IsAccepted()
    {
        // Leaders and followers are ranked as separate contests, so the same rank appearing
        // once in each role is expected rather than a collision.
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldNotContain(ValidationErrorCodes.CompetitorRankDuplicate);
    }

    [Fact]
    public void Competitor_RankedZero_IsRejected()
    {
        var finals = ScenarioParts.FinalsRound();

        // DEFECT: rank 0. Placements are positive integers starting at 1
        //         →  COMPETITOR_RANK_INVALID
        finals.Competitors[0].Rank = 0;

        Validate(EventWithRounds(ScenarioParts.PrelimRound(leaders: 11, followers: 11), finals))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.CompetitorRankInvalid);
    }
}
