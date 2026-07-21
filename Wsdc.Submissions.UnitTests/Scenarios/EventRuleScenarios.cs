using Shouldly;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;

namespace Wsdc.Submissions.UnitTests.Scenarios;

/// <summary>
/// Event-level rules: the event key, name, dates, venue details and staff composition.
/// </summary>
/// <remarks>
/// The defect lives in the event itself, so each scenario spells the whole event out rather
/// than going through a helper.
/// </remarks>
public class EventRuleScenarios : SubmissionScenario
{
    /// <summary>
    /// A submission that is valid in every respect. Each scenario below is this event with one
    /// field changed.
    /// </summary>
    private static Event ValidEvent() => new()
    {
        Id = ScenarioParts.EventKey,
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
        Staff = ScenarioParts.FullStaff(),
        DivisionsRegistry =
        [
            ScenarioParts.CleanDivision(DivisionType.Newcomer),
            ScenarioParts.CleanDivision(DivisionType.Novice)
        ],
        DivisionsNonRegistry = ["Open Strictly"]
    };

    [Fact]
    public void AValidEvent_ProducesNoFindings()
    {
        var result = Validate(ValidEvent());

        result.BlockingCodes.ShouldBeEmpty(result.Report);
        result.WarningCodes.ShouldBeEmpty(result.Report);
    }

    [Fact]
    public void EventKey_WithoutTheSubmissionYearAndMonth_IsRejected()
    {
        var @event = ValidEvent();

        // DEFECT: the event key is the bare WSDC UUID with no _YYYYMM suffix
        //         →  EVENT_ID_INVALID_FORMAT
        @event.Id = "3f2504e0-4f89-11d3-9a0c-0305e82c3301";

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.EventIdInvalidFormat);
    }

    [Fact]
    public void EventKey_WithAnImpossibleMonth_IsRejected()
    {
        var @event = ValidEvent();

        // DEFECT: month 13 in the event key suffix
        //         →  EVENT_ID_INVALID_FORMAT
        @event.Id = "3f2504e0-4f89-11d3-9a0c-0305e82c3301_202513";

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.EventIdInvalidFormat);
    }

    [Fact]
    public void EventKey_WhenMissingEntirely_IsRejected()
    {
        var @event = ValidEvent();

        // DEFECT: no event key supplied  →  EVENT_ID_REQUIRED
        @event.Id = string.Empty;

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.EventIdRequired);
    }

    [Fact]
    public void EventDates_EndingBeforeTheyStart_AreRejected()
    {
        var @event = ValidEvent();

        @event.EventStartDate = new DateTime(2025, 5, 4);
        // DEFECT: the event ends two days before it starts
        //         →  EVENT_INVALID_DATE_RANGE
        @event.EventEndDate = new DateTime(2025, 5, 2);

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.EventInvalidDateRange);
    }

    [Fact]
    public void EventDates_OnASingleDay_AreAccepted()
    {
        var @event = ValidEvent();

        // A one-day event: start and end fall on the same calendar date.
        @event.EventStartDate = new DateTime(2025, 5, 4);
        @event.EventEndDate = new DateTime(2025, 5, 4);

        Validate(@event).BlockingCodes.ShouldNotContain(ValidationErrorCodes.EventInvalidDateRange);
    }

    [Fact]
    public void VenueCountry_AsAThreeLetterCode_IsRejected()
    {
        var @event = ValidEvent();

        // DEFECT: ISO 3166-1 alpha-2 is required, and "USA" is the alpha-3 code
        //         →  VENUE_COUNTRY_INVALID
        @event.VenueCountry = "USA";

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.VenueCountryInvalid);
    }

    [Fact]
    public void VenueAddress_WhenTheStreetIsMissing_IsRejected()
    {
        var @event = ValidEvent();

        // DEFECT: address line 1 is required  →  VENUE_ADDRESS1_REQUIRED
        @event.VenueAddress1 = string.Empty;

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.VenueAddress1Required);
    }

    [Fact]
    public void VenueAddress_WithoutTheOptionalSecondLine_IsAccepted()
    {
        var @event = ValidEvent();

        // Address line 2 and state/province are both optional.
        @event.VenueAddress2 = string.Empty;
        @event.VenueStateOrProvince = string.Empty;

        Validate(@event).BlockingCodes.ShouldBeEmpty();
    }

    [Fact]
    public void Staff_PaddedToThreeButWithoutAScorer_IsRejected()
    {
        var @event = ValidEvent();

        @event.Staff =
        [
            new Staff { WsdcId = "1001", Type = StaffType.Director, Name = "Dana Director" },
            new Staff { WsdcId = "1002", Type = StaffType.ChiefJudge, Name = "Casey Chief" },
            // DEFECT: a Raw Score Judge where the Scorer should be. Three staff are present,
            //         so a head count would pass, but the required Scorer role is unfilled
            //         →  STAFF_MISSING_SCORER
            new Staff { WsdcId = "1004", Type = StaffType.RawScoreJudge, Name = "Robin Raw" }
        ];

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.StaffMissingScorer);
    }

    [Fact]
    public void Staff_WithoutADirector_IsRejected()
    {
        var @event = ValidEvent();

        @event.Staff =
        [
            // DEFECT: no Director among the staff  →  STAFF_MISSING_DIRECTOR
            new Staff { WsdcId = "1002", Type = StaffType.ChiefJudge, Name = "Casey Chief" },
            new Staff { WsdcId = "1003", Type = StaffType.Scorer, Name = "Sam Scorer" }
        ];

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.StaffMissingDirector);
    }

    [Fact]
    public void Staff_WithoutAChiefJudge_IsRejected()
    {
        var @event = ValidEvent();

        @event.Staff =
        [
            new Staff { WsdcId = "1001", Type = StaffType.Director, Name = "Dana Director" },
            // DEFECT: no Chief Judge among the staff  →  STAFF_MISSING_CHIEF_JUDGE
            new Staff { WsdcId = "1003", Type = StaffType.Scorer, Name = "Sam Scorer" }
        ];

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.StaffMissingChiefJudge);
    }

    [Fact]
    public void Staff_WithExactlyTheThreeRequiredRoles_IsAccepted()
    {
        var @event = ValidEvent();

        // The three required roles and nothing else: the smallest staff an event can submit.
        @event.Staff =
        [
            new Staff { WsdcId = "1001", Type = StaffType.Director, Name = "Dana Director" },
            new Staff { WsdcId = "1002", Type = StaffType.ChiefJudge, Name = "Casey Chief" },
            new Staff { WsdcId = "1003", Type = StaffType.Scorer, Name = "Sam Scorer" }
        ];

        Validate(@event).BlockingCodes.ShouldBeEmpty();
    }

    [Fact]
    public void Divisions_WithOnlyOneRegistryDivision_IsRejected()
    {
        var @event = ValidEvent();

        // DEFECT: a registry event must offer at least two skill-level divisions
        //         →  DIVISIONS_TOO_FEW
        @event.DivisionsRegistry = [ScenarioParts.CleanDivision(DivisionType.Novice)];

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.DivisionsTooFew);
    }

    [Fact]
    public void Divisions_HoldingTheSameSkillLevelTwice_IsRejected()
    {
        var @event = ValidEvent();

        @event.DivisionsRegistry =
        [
            ScenarioParts.CleanDivision(DivisionType.Novice),
            // DEFECT: a second Novice contest. An event may hold only one Jack and Jill per
            //         skill level  →  DIVISIONS_DUPLICATE_TYPE
            ScenarioParts.CleanDivision(DivisionType.Novice)
        ];

        Validate(@event).BlockingCodes.ShouldContain(ValidationErrorCodes.DivisionsDuplicateType);
    }
}
