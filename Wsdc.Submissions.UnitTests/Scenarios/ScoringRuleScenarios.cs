using Shouldly;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;

namespace Wsdc.Submissions.UnitTests.Scenarios;

/// <summary>
/// Scoring rules: panel composition, who supplies the raw score, and the score values each
/// round type accepts.
/// </summary>
public class ScoringRuleScenarios : SubmissionScenario
{
    private static Event EventWithRounds(Round prelims, Round finals) =>
        ScenarioParts.EventWith(
            ScenarioParts.Division(DivisionType.Novice, prelims, finals),
            ScenarioParts.CleanDivision());

    [Fact]
    public void Competitor_WithOnlyThreeScores_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: three scoring entries on this competitor. A competitor carries between 4
        //         and 20, and dropping to three also removes the chief judge's raw score
        //         →  SCORING_ENTRIES_TOO_FEW
        prelims.Competitors[0].ScoringEntries =
            prelims.Competitors[0].ScoringEntries.Take(3).ToList();

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.ScoringEntriesTooFew);
    }

    [Fact]
    public void Competitor_WithNoChiefJudgeScore_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: the chief judge's entry demoted to an ordinary panel judge, leaving nobody
        //         supplying the raw score for this competitor  →  CHIEF_JUDGE_MISSING
        prelims.Competitors[0].ScoringEntries
            .Single(e => e.JudgeType == JudgeType.ChiefJudge).JudgeType = JudgeType.Judge;

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.ChiefJudgeMissing);
    }

    [Fact]
    public void Competitor_WithBothAChiefJudgeAndARawScoreJudge_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: a panel judge relabelled as a raw score judge, so this competitor now has
        //         two raw scores where exactly one is expected  →  CHIEF_JUDGE_MULTIPLE
        prelims.Competitors[0].ScoringEntries[0].JudgeType = JudgeType.RawScoreJudge;

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.ChiefJudgeMultiple);
    }

    [Fact]
    public void Role_RawScoredByBothTheChiefJudgeAndARawScoreJudge_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);
        var leaders = prelims.Competitors
            .Where(c => c.Participants[0].Type == ParticipantType.Leader)
            .ToList();

        // DEFECT: one leader raw scored by a raw score judge while the rest are raw scored by
        //         the chief judge. The two may split the roles between them, but must not
        //         both score the same role  →  RAW_SCORE_JUDGE_ROLE_CONFLICT
        var entry = leaders[0].ScoringEntries.Single(e => e.JudgeType == JudgeType.ChiefJudge);
        entry.JudgeType = JudgeType.RawScoreJudge;
        entry.JudgeWsdcId = "1004";
        entry.JudgeName = "Robin Raw";

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.RawScoreJudgeRoleConflict);
    }

    [Fact]
    public void ChiefJudgeAndRawScoreJudge_TakingOneRoleEach_IsAccepted()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // The chief judge raw scores every leader; a raw score judge covers every follower.
        // This is the split the rules explicitly allow.
        foreach (var follower in prelims.Competitors.Where(c => c.Participants[0].Type == ParticipantType.Follower))
        {
            var entry = follower.ScoringEntries.Single(e => e.JudgeType == JudgeType.ChiefJudge);
            entry.JudgeType = JudgeType.RawScoreJudge;
            entry.JudgeWsdcId = "1004";
            entry.JudgeName = "Robin Raw";
        }

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldBeEmpty();
    }

    [Fact]
    public void PrelimScore_OutsideTheCallbackPointValues_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: 7 is not a callback point value. Prelims use 10 (yes), 4.5/4.3/4.2
        //         (alt 1/2/3) and 0 (no)  →  PRELIM_SCORE_INVALID
        prelims.Competitors[0].ScoringEntries[0].Score = "7";

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.PrelimScoreInvalid);
    }

    [Fact]
    public void FinalsScore_WithLeadingZeros_IsRejected()
    {
        var finals = ScenarioParts.FinalsRound();

        // DEFECT: "007" is not a plain placement. Finals scores are positive integers with no
        //         leading zeros  →  FINALS_SCORE_INVALID
        finals.Competitors[0].ScoringEntries[0].Score = "007";

        Validate(EventWithRounds(ScenarioParts.PrelimRound(leaders: 11, followers: 11), finals))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.FinalsScoreInvalid);
    }

    [Fact]
    public void ScoringEntry_WithNoJudgeType_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: judge type left unset. Every scoring entry declares whether it came from a
        //         panel judge, the chief judge or a raw score judge  →  INVALID_JUDGE_TYPE
        prelims.Competitors[0].ScoringEntries[0].JudgeType = JudgeType.Undefined;

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.JudgeTypeInvalid);
    }

    [Fact]
    public void ScoringEntries_WithTheSameJudgeTwice_IsRejected()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // DEFECT: the second panel judge given the first judge's WSDC ID, so the same judge
        //         appears to have scored this competitor twice  →  JUDGE_DUPLICATE_ID
        prelims.Competitors[0].ScoringEntries[1].JudgeWsdcId =
            prelims.Competitors[0].ScoringEntries[0].JudgeWsdcId;

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldContain(ValidationErrorCodes.JudgeDuplicateId);
    }

    [Fact]
    public void ScoringEntries_FromJudgesWithoutWsdcIds_AreAccepted()
    {
        var prelims = ScenarioParts.PrelimRound(leaders: 11, followers: 11);

        // Two judges with no WSDC ID must not read as duplicates of one another.
        prelims.Competitors[0].ScoringEntries[0].JudgeWsdcId = string.Empty;
        prelims.Competitors[0].ScoringEntries[1].JudgeWsdcId = string.Empty;

        Validate(EventWithRounds(prelims, ScenarioParts.FinalsRound()))
            .BlockingCodes.ShouldNotContain(ValidationErrorCodes.JudgeDuplicateId);
    }
}
