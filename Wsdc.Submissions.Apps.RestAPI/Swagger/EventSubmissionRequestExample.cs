using Swashbuckle.AspNetCore.Filters;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;

namespace Wsdc.Submissions.Apps.RestAPI.Swagger;

/// <summary>
/// Provides a single example request payload for EventResultsRequest in Swagger documentation.
/// Names and IDs are anonymized. The payload is a valid submission: it is covered by a test that
/// runs it through the submission validators.
/// </summary>
public class EventSubmissionRequestExample : IExamplesProvider<EventResultsRequest>
{
    #region Score Constants
    private const string ScoreYes = "10";
    private const string ScoreNo = "0";
    private const string ScoreAlt1 = "4.5";
    private const string ScoreAlt2 = "4.3";
    private const string ScoreAlt3 = "4.2";
    #endregion

    #region Callback Constants
    private const string CallbackYes = "y";
    private const string CallbackNo = "n";
    private const string CallbackAlt1 = "A1";
    private const string CallbackAlt2 = "A2";
    private const string CallbackAlt3 = "A3";
    #endregion

    #region Composition Constants
    private const int LeaderCount = 20;
    private const int FollowerCount = 26;
    private const int PromotedPerRole = 10;
    private const int AlternatesPerRole = 3;

    /// <summary>
    /// Index of the follower demonstrating a competitor with no WSDC ID, disambiguated by a
    /// correlation ID instead. Only used in divisions that do not require a WSDC ID.
    /// </summary>
    private const int FollowerWithoutWsdcId = 8;

    private const string FollowerCorrelationId = "c7a1f0f4-6d2e-4a1b-9f3c-5e8d0b2a1c44";

    /// <summary>
    /// Distinct, purely alphabetic name stems. Participant and judge names allow letters,
    /// spaces, periods, apostrophes and hyphens only, so these must not contain digits.
    /// </summary>
    private static readonly string[] NameStems =
    [
        "Alpha", "Bravo", "Charlie", "Delta", "Echo", "Foxtrot", "Golf", "Hotel", "India",
        "Juliet", "Kilo", "Lima", "Mike", "November", "Oscar", "Papa", "Quebec", "Romeo",
        "Sierra", "Tango", "Uniform", "Victor", "Whiskey", "Xray", "Yankee", "Zulu"
    ];

    private static readonly string[] PanelJudgeNames =
    [
        "Jamie Panel", "Jordan Panel", "Riley Panel", "Quinn Panel", "Avery Panel"
    ];

    private const string ChiefJudgeName = "Casey Chief";
    private const string ChiefJudgeWsdcId = "1002";
    #endregion

    /// <summary>
    /// Returns the example EventResultsRequest
    /// </summary>
    public EventResultsRequest GetExamples()
    {
        return new EventResultsRequest
        {
            Event = new Event
            {
                Id = "3f2504e0-4f89-11d3-9a0c-0305e82c3301_202505",
                EventName = "The Test Event",
                EventStartDate = new DateTime(2025, 5, 2),
                EventEndDate = new DateTime(2025, 5, 4),
                VenueName = "The Test Event Venue",
                VenueAddress1 = "Venue address line 1",
                VenueAddress2 = "Venue address line 2",
                VenueCity = "Venue City",
                VenueStateOrProvince = "IL",
                VenuePostalCode = "12345",
                VenueCountry = "US",
                Staff = CreateStaffList(),
                DivisionsRegistry =
                [
                    // Novice does not require a WSDC ID, so it shows the correlation-ID case.
                    CreateDivision(DivisionType.Novice, requireWsdcId: false),

                    // Intermediate and above require a WSDC ID for every competitor.
                    CreateDivision(DivisionType.Intermediate, requireWsdcId: true)
                ],
                DivisionsNonRegistry = ["Open Strictly", "Rising Star"]
            }
        };
    }

    #region Staff

    /// <summary>
    /// An event requires at least a Director, a Chief Judge and a Scorer.
    /// </summary>
    private static List<Staff> CreateStaffList()
    {
        return
        [
            new()
            {
                WsdcId = "1001", Type = StaffType.Director, Name = "Dana Director",
                Email = "director@example.com", Phone = "+15555550101"
            },
            new()
            {
                WsdcId = ChiefJudgeWsdcId, Type = StaffType.ChiefJudge, Name = ChiefJudgeName,
                Email = "chiefjudge@example.com", Phone = "+15555550102"
            },
            new()
            {
                WsdcId = "1003", Type = StaffType.Scorer, Name = "Sam Scorer",
                Email = "scorer@example.com", Phone = "+15555550103"
            }
        ];
    }

    #endregion

    #region Divisions

    /// <summary>
    /// Builds a division running prelims followed by finals.
    /// </summary>
    private static Division CreateDivision(DivisionType type, bool requireWsdcId)
    {
        return new Division
        {
            Type = type,
            Rounds = [CreatePrelimRound(requireWsdcId), CreateFinalRound(requireWsdcId)]
        };
    }

    #endregion

    #region Prelim Round

    /// <summary>
    /// Creates the prelim round: one entry per dancer, ranked within each role.
    /// </summary>
    private static Round CreatePrelimRound(bool requireWsdcId)
    {
        var competitors = new List<Competitor>();

        for (var i = 0; i < LeaderCount; i++)
        {
            competitors.Add(CreatePrelimCompetitor(ParticipantType.Leader, i, requireWsdcId));
        }

        for (var i = 0; i < FollowerCount; i++)
        {
            competitors.Add(CreatePrelimCompetitor(ParticipantType.Follower, i, requireWsdcId));
        }

        return new Round
        {
            Type = RoundType.Prelims,
            ScoreCaptureType = ScoreCaptureType.Digital,
            Competitors = competitors
        };
    }

    /// <summary>
    /// Creates a single prelim competitor with four panel judges plus the chief judge's raw score.
    /// The first ten of each role are promoted, the next three are alternates, the rest are not.
    /// </summary>
    private static Competitor CreatePrelimCompetitor(ParticipantType role, int index, bool requireWsdcId)
    {
        var (callback, score) = CallbackFor(index);

        var scoringEntries = PanelJudgeNames
            .Take(4)
            .Select((judgeName, judgeIndex) => new ScoringEntry
            {
                JudgeWsdcId = $"{2001 + judgeIndex}",
                JudgeName = judgeName,
                JudgeType = JudgeType.Judge,
                Score = score,
                Violation = ""
            })
            .ToList();

        scoringEntries.Add(new ScoringEntry
        {
            JudgeWsdcId = ChiefJudgeWsdcId,
            JudgeName = ChiefJudgeName,
            JudgeType = JudgeType.ChiefJudge,
            Score = score,
            Violation = ""
        });

        return new Competitor
        {
            Callback = callback,
            Rank = index + 1,
            Participants = [CreateParticipant(role, index, requireWsdcId)],
            ScoringEntries = scoringEntries
        };
    }

    /// <summary>
    /// Maps a competitor's position within its role to a callback designation and the matching
    /// callback point value.
    /// </summary>
    private static (string Callback, string Score) CallbackFor(int index)
    {
        if (index < PromotedPerRole)
        {
            return (CallbackYes, ScoreYes);
        }

        return (index - PromotedPerRole) switch
        {
            0 => (CallbackAlt1, ScoreAlt1),
            1 => (CallbackAlt2, ScoreAlt2),
            2 => (CallbackAlt3, ScoreAlt3),
            _ => (CallbackNo, ScoreNo)
        };
    }

    #endregion

    #region Final Round

    /// <summary>
    /// Creates the final round: one entry per couple, drawn from the promoted competitors.
    /// </summary>
    private static Round CreateFinalRound(bool requireWsdcId)
    {
        // Placements awarded by each of the five panel judges, one row per couple.
        string[][] panelScores =
        [
            ["3", "1", "1", "7", "2"],
            ["6", "4", "3", "1", "3"],
            ["4", "6", "2", "3", "8"],
            ["7", "5", "4", "10", "4"],
            ["5", "3", "8", "5", "9"],
            ["1", "10", "5", "8", "6"],
            ["8", "8", "6", "2", "5"],
            ["2", "2", "10", "9", "7"],
            ["10", "9", "7", "4", "1"],
            ["9", "7", "9", "6", "10"]
        ];

        var competitors = panelScores
            .Select((scores, index) => CreateFinalCompetitor(index, scores, requireWsdcId))
            .ToList();

        return new Round
        {
            Type = RoundType.Finals,
            ScoreCaptureType = ScoreCaptureType.Digital,
            Competitors = competitors
        };
    }

    /// <summary>
    /// Creates a single final round competitor: a leader/follower pair scored by five panel
    /// judges plus the chief judge.
    /// </summary>
    private static Competitor CreateFinalCompetitor(int index, string[] panelScores, bool requireWsdcId)
    {
        var scoringEntries = panelScores
            .Select((score, judgeIndex) => new ScoringEntry
            {
                JudgeWsdcId = $"{2001 + judgeIndex}",
                JudgeName = PanelJudgeNames[judgeIndex],
                JudgeType = JudgeType.Judge,
                Score = score,
                Violation = ""
            })
            .ToList();

        scoringEntries.Add(new ScoringEntry
        {
            JudgeWsdcId = ChiefJudgeWsdcId,
            JudgeName = ChiefJudgeName,
            JudgeType = JudgeType.ChiefJudge,
            Score = panelScores[0],
            Violation = ""
        });

        return new Competitor
        {
            Callback = null,
            Rank = index + 1,
            Participants =
            [
                CreateParticipant(ParticipantType.Leader, index, requireWsdcId),
                CreateParticipant(ParticipantType.Follower, index, requireWsdcId)
            ],
            ScoringEntries = scoringEntries
        };
    }

    #endregion

    #region Participants

    /// <summary>
    /// Creates a participant for the given role and position. In divisions that do not require a
    /// WSDC ID, one follower is left without one to show correlation-ID disambiguation.
    /// </summary>
    private static Participant CreateParticipant(ParticipantType role, int index, bool requireWsdcId)
    {
        var showsCorrelationIdCase = !requireWsdcId
                                     && role == ParticipantType.Follower
                                     && index == FollowerWithoutWsdcId;

        var wsdcIdBase = role == ParticipantType.Leader ? 101 : 201;

        return new Participant
        {
            WsdcId = showsCorrelationIdCase ? string.Empty : $"{wsdcIdBase + index}",
            Type = role,
            Name = $"{NameStems[index]} {role}",
            CorrelationId = showsCorrelationIdCase ? FollowerCorrelationId : null
        };
    }

    #endregion
}
