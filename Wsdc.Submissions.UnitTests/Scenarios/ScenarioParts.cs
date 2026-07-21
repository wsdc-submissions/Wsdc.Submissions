using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;

namespace Wsdc.Submissions.UnitTests.Scenarios;

/// <summary>
/// Small, explicit builders for the repetitive parts of a submission, so a scenario test can
/// spell out the interesting part of the model inline and delegate only the bulk.
/// </summary>
/// <remarks>
/// Every helper produces valid data. A scenario introduces its defect in the test body, on a
/// line marked with a DEFECT comment, so the intended violation is always visible next to the
/// error code the test expects.
/// </remarks>
internal static class ScenarioParts
{
    /// <summary>A well-formed event key: WSDC-issued UUID, underscore, submission year and month.</summary>
    public const string EventKey = "3f2504e0-4f89-11d3-9a0c-0305e82c3301_202505";

    private static readonly string[] Names =
    [
        "Alpha", "Bravo", "Charlie", "Delta", "Echo", "Foxtrot", "Golf", "Hotel", "India",
        "Juliet", "Kilo", "Lima", "Mike", "November", "Oscar", "Papa", "Quebec", "Romeo",
        "Sierra", "Tango", "Uniform", "Victor", "Whiskey", "Xray", "Yankee", "Zulu"
    ];

    /// <summary>
    /// A valid event carrying the supplied registry divisions. Every field is spelled out here
    /// so a scenario can show only the part it is breaking.
    /// </summary>
    public static Event EventWith(params Division[] divisions) => new()
    {
        Id = EventKey,
        EventName = "The Test Event",
        EventStartDate = new DateTime(2025, 5, 2),
        EventEndDate = new DateTime(2025, 5, 4),
        VenueName = "The Test Venue",
        VenueAddress1 = "100 Main Street",
        VenueAddress2 = "Suite 200",
        VenueCity = "Chicago",
        VenueStateOrProvince = "IL",
        VenuePostalCode = "60601",
        VenueCountry = "US",
        Staff = FullStaff(),
        DivisionsRegistry = divisions.ToList(),
        DivisionsNonRegistry = ["Open Strictly"]
    };

    /// <summary>
    /// A division running the supplied rounds.
    /// </summary>
    public static Division Division(DivisionType type, params Round[] rounds) => new()
    {
        Type = type,
        Rounds = rounds.ToList()
    };

    /// <summary>
    /// A well-formed Tier 2 division: 11 per role in prelims, then five couples in finals.
    /// Chart 6 makes prelims optional at Tier 2, so this contributes no findings of its own.
    /// Used to pad a submission out to the two-division minimum.
    /// </summary>
    public static Division CleanDivision(DivisionType type = DivisionType.Newcomer) =>
        Division(type, PrelimRound(leaders: 11, followers: 11), FinalsRound());

    /// <summary>
    /// The three staff roles every event must include.
    /// </summary>
    public static List<Staff> FullStaff() =>
    [
        StaffMember(StaffType.Director, "Dana Director", "1001"),
        StaffMember(StaffType.ChiefJudge, "Casey Chief", "1002"),
        StaffMember(StaffType.Scorer, "Sam Scorer", "1003")
    ];

    /// <summary>
    /// A single valid staff member.
    /// </summary>
    public static Staff StaffMember(
        StaffType type = StaffType.ChiefJudge,
        string name = "Casey Chief",
        string wsdcId = "1002") => new()
    {
        WsdcId = wsdcId,
        Type = type,
        Name = name,
        Email = "staff@example.com",
        Phone = "+15555550100"
    };

    /// <summary>
    /// A prelim round holding one entry per dancer, ranked within each role.
    /// </summary>
    /// <param name="leaders">Number of leaders entered.</param>
    /// <param name="followers">Number of followers entered.</param>
    /// <param name="type">Round stage; defaults to Prelims.</param>
    public static Round PrelimRound(int leaders, int followers, RoundType type = RoundType.Prelims)
    {
        var competitors = new List<Competitor>();

        for (var i = 0; i < leaders; i++)
        {
            competitors.Add(Entry(ParticipantType.Leader, i));
        }

        for (var i = 0; i < followers; i++)
        {
            competitors.Add(Entry(ParticipantType.Follower, i));
        }

        return new Round
        {
            Type = type,
            ScoreCaptureType = ScoreCaptureType.Digital,
            Competitors = competitors
        };
    }

    /// <summary>
    /// A finals round holding one entry per couple.
    /// </summary>
    /// <param name="couples">Number of couples in the final.</param>
    public static Round FinalsRound(int couples = 5)
    {
        var competitors = new List<Competitor>();

        for (var i = 0; i < couples; i++)
        {
            competitors.Add(new Competitor
            {
                Callback = null,
                Rank = i + 1,
                Participants = [Dancer(ParticipantType.Leader, i), Dancer(ParticipantType.Follower, i)],
                ScoringEntries = PanelPlusChiefJudge($"{i + 1}")
            });
        }

        return new Round
        {
            Type = RoundType.Finals,
            ScoreCaptureType = ScoreCaptureType.Digital,
            Competitors = competitors
        };
    }

    /// <summary>
    /// A single prelim entry: one dancer, promoted, with a full set of scores.
    /// </summary>
    public static Competitor Entry(ParticipantType role, int index) => new()
    {
        Callback = "y",
        Rank = index + 1,
        Participants = [Dancer(role, index)],
        ScoringEntries = PanelPlusChiefJudge("10")
    };

    /// <summary>
    /// A dancer with a WSDC ID and an alphabetic name.
    /// </summary>
    public static Participant Dancer(ParticipantType role, int index) => new()
    {
        WsdcId = $"{(role == ParticipantType.Leader ? 101 : 201) + index}",
        Type = role,
        Name = $"{Names[index % Names.Length]} {role}"
    };

    /// <summary>
    /// Four panel judges plus the Chief Judge's raw score: the minimum valid scoring panel.
    /// </summary>
    public static List<ScoringEntry> PanelPlusChiefJudge(string score)
    {
        var entries = new List<ScoringEntry>();

        for (var i = 0; i < 4; i++)
        {
            entries.Add(new ScoringEntry
            {
                JudgeWsdcId = $"{2001 + i}",
                JudgeName = $"{Names[i]} Judge",
                JudgeType = JudgeType.Judge,
                Score = score
            });
        }

        entries.Add(new ScoringEntry
        {
            JudgeWsdcId = "1002",
            JudgeName = "Casey Chief",
            JudgeType = JudgeType.ChiefJudge,
            Score = score
        });

        return entries;
    }
}
