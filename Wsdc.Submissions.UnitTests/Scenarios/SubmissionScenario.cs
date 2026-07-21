using FluentValidation;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Services.Validators;

namespace Wsdc.Submissions.UnitTests.Scenarios;

/// <summary>
/// Base for scenario tests. Each scenario builds a submission that is valid apart from one
/// deliberate defect, marked in the test body with a DEFECT comment naming the error code it
/// is expected to produce.
/// </summary>
public abstract class SubmissionScenario
{
    private static readonly IValidator<EventResultsRequest> Validator = new EventSubmissionRequestValidator();

    /// <summary>
    /// Runs the submission validators over an event and splits the findings by severity.
    /// </summary>
    protected static ScenarioResult Validate(Event @event)
    {
        return ScenarioResult.From(Validator.Validate(new EventResultsRequest { Event = @event }));
    }
}
