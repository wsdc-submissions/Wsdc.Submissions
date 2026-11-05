using FluentValidation;
using FluentValidation.Results;
using Shouldly;
using Wsdc.Submissions.Core;
using Wsdc.Submissions.Services.Validators.Helpers;

namespace Wsdc.Submissions.UnitTests.Core;

/// <summary>
/// Covers the split between blocking errors and non-blocking warnings. Several submission rules
/// are explicitly "flagged but do not prevent submission", so warnings must survive onto a
/// successful response rather than being dropped or turned into a rejection.
/// </summary>
public class WarningsChannelTests
{
    private static ValidationFailure Failure(string code, Severity severity)
    {
        return new ValidationFailure("Event.Something", $"{code} message")
        {
            ErrorCode = code,
            Severity = severity
        };
    }

    [Fact]
    public void Partition_SeparatesErrorsFromWarnings()
    {
        var failures = new[]
        {
            Failure("BLOCKING", Severity.Error),
            Failure("ADVISORY", Severity.Warning),
            Failure("NOTE", Severity.Info)
        };

        var (errors, warnings) = ValidationErrorConverter.Partition(failures);

        errors.Select(e => e.ErrorCode).ShouldBe(["BLOCKING"]);
        warnings.Select(w => w.ErrorCode).ShouldBe(["ADVISORY", "NOTE"], ignoreOrder: true);
    }

    [Fact]
    public void Partition_WithOnlyWarnings_ProducesNoErrors()
    {
        var (errors, warnings) = ValidationErrorConverter.Partition([Failure("ADVISORY", Severity.Warning)]);

        errors.ShouldBeEmpty();
        warnings.Count.ShouldBe(1);
    }

    [Fact]
    public void SuccessResponse_CarriesWarningsWithoutBeingMarkedAsFailed()
    {
        var warnings = new List<ServiceError>
        {
            new("ADVISORY", "Round count does not match the tier", "Event", ErrorSeverity.Warning)
        };

        var response = ServiceResponse<string>.Success("payload", warnings);

        response.HasErrors.ShouldBeFalse();
        response.HasWarnings.ShouldBeTrue();
        response.Data.ShouldBe("payload");
        response.Warnings.Count.ShouldBe(1);
    }

    [Fact]
    public void SuccessResponse_WithoutWarnings_ReportsNone()
    {
        var response = ServiceResponse<string>.Success("payload");

        response.HasErrors.ShouldBeFalse();
        response.HasWarnings.ShouldBeFalse();
    }

    [Fact]
    public void FailureResponse_CarriesBothErrorsAndWarnings()
    {
        var errors = new List<ServiceError> { new("BLOCKING", "nope", "Event", ErrorSeverity.Error) };
        var warnings = new List<ServiceError> { new("ADVISORY", "hmm", "Event", ErrorSeverity.Warning) };

        var response = ServiceResponse<string>.Failure(errors, warnings);

        response.HasErrors.ShouldBeTrue();
        response.HasWarnings.ShouldBeTrue();
        response.Data.ShouldBeNull();
    }
}
