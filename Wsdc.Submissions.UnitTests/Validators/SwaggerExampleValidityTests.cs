using FluentValidation;
using Shouldly;
using Wsdc.Submissions.Apps.RestAPI.Swagger;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Services.Validators;

namespace Wsdc.Submissions.UnitTests.Validators;

/// <summary>
/// The payload published in the Swagger documentation is what integrators copy, so it has to
/// satisfy the very rules the API enforces.
/// </summary>
public class SwaggerExampleValidityTests
{
    private readonly IValidator<EventResultsRequest> _validator = new EventSubmissionRequestValidator();

    [Fact]
    public void SwaggerRequestExample_PassesValidation()
    {
        var example = new EventSubmissionRequestExample().GetExamples();

        var result = _validator.Validate(example);

        var report = string.Join(
            Environment.NewLine,
            result.Errors.Select(e => $"{e.ErrorCode} @ {e.PropertyName}: {e.ErrorMessage}"));

        result.IsValid.ShouldBeTrue($"The documented example must be a valid submission:{Environment.NewLine}{report}");
    }
}
