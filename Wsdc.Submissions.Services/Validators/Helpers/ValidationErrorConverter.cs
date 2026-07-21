using FluentValidation.Results;
using Wsdc.Submissions.Core;

namespace Wsdc.Submissions.Services.Validators.Helpers;

/// <summary>
/// Helper class to convert validation failures to ServiceError format
/// </summary>
public static class ValidationErrorConverter
{
    /// <summary>
    /// Converts ValidationFailure to ServiceError
    /// </summary>
    /// <param name="failure">The validation failure</param>
    /// <returns>ServiceError instance</returns>
    public static ServiceError ToServiceError(ValidationFailure failure)
    {
        return new ServiceError
        {
            ErrorCode = failure.ErrorCode,
            Message = failure.ErrorMessage,
            PropertyPath = failure.PropertyName,
            Severity = MapSeverity(failure.Severity)
        };
    }

    /// <summary>
    /// Converts a list of validation failures to ServiceError list
    /// </summary>
    /// <param name="failures">List of validation failures</param>
    /// <returns>List of ServiceError instances</returns>
    public static List<ServiceError> ToServiceErrors(IEnumerable<ValidationFailure> failures)
    {
        return failures.Select(ToServiceError).ToList();
    }

    /// <summary>
    /// Splits validation failures into blocking errors and non-blocking warnings.
    /// </summary>
    /// <remarks>
    /// FluentValidation reports a result as invalid whenever any failure is present, regardless
    /// of severity. Callers must therefore branch on the error list produced here rather than on
    /// <c>ValidationResult.IsValid</c>, or warning-only submissions would be rejected.
    /// </remarks>
    /// <param name="failures">The validation failures to partition</param>
    /// <returns>The blocking errors and the non-blocking warnings</returns>
    public static (List<ServiceError> Errors, List<ServiceError> Warnings) Partition(
        IEnumerable<ValidationFailure> failures)
    {
        var errors = new List<ServiceError>();
        var warnings = new List<ServiceError>();

        foreach (var failure in failures)
        {
            var serviceError = ToServiceError(failure);

            if (serviceError.Severity >= ErrorSeverity.Error)
            {
                errors.Add(serviceError);
            }
            else
            {
                warnings.Add(serviceError);
            }
        }

        return (errors, warnings);
    }

    /// <summary>
    /// Maps validation Severity to our ErrorSeverity enum
    /// </summary>
    private static ErrorSeverity MapSeverity(FluentValidation.Severity severity)
    {
        return severity switch
        {
            FluentValidation.Severity.Error => ErrorSeverity.Error,
            FluentValidation.Severity.Warning => ErrorSeverity.Warning,
            FluentValidation.Severity.Info => ErrorSeverity.Info,
            _ => ErrorSeverity.Error
        };
    }
}
