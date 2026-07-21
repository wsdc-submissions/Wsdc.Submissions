using FluentValidation;
using Microsoft.Extensions.Logging;
using Wsdc.Submissions.Core;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Services.Abstract;
using Wsdc.Submissions.Services.Validators.Constants;
using Wsdc.Submissions.Services.Validators.Helpers;

namespace Wsdc.Submissions.Services;

/// <summary>
/// Service for submitting WSDC event data
/// </summary>
public class WsdcSubmissionsService : IWsdcSubmissionsService
{
    private readonly IValidator<EventResultsRequest> _validator;
    private readonly ISubmissionResultBuilder _resultBuilder;
    private readonly IEventRegistryChecker _registryChecker;
    private readonly ILogger<WsdcSubmissionsService> _logger;

    public WsdcSubmissionsService(
        IValidator<EventResultsRequest> validator,
        ISubmissionResultBuilder resultBuilder,
        IEventRegistryChecker registryChecker,
        ILogger<WsdcSubmissionsService> logger)
    {
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _resultBuilder = resultBuilder ?? throw new ArgumentNullException(nameof(resultBuilder));
        _registryChecker = registryChecker ?? throw new ArgumentNullException(nameof(registryChecker));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<ServiceResponse<SubmissionResultResponse>> SubmitEventDataAsync(EventResultsRequest request)
    {
        _logger.LogInformation("Starting event data submission");

        // Validate input
        if (request == null)
        {
            _logger.LogWarning("Submission request received with null payload");
            return ServiceResponse<SubmissionResultResponse>.Failure(
                ValidationConstants.ErrorCodeValidationError,
                "Request cannot be null",
                "$",
                ErrorSeverity.Error
            );
        }

        // Perform validation. Warnings do not block a submission, so branch on the error list
        // rather than on IsValid, which is false whenever any failure is present.
        var validationResult = await _validator.ValidateAsync(request);
        var (errors, warnings) = ValidationErrorConverter.Partition(validationResult.Errors);

        // Event details that disagree with the registry are flagged, never blocking.
        warnings.AddRange(await _registryChecker.CheckAsync(request.Event));

        if (errors.Count > 0)
        {
            _logger.LogWarning(
                "Event data submission failed validation with {ErrorCount} errors and {WarningCount} warnings",
                errors.Count,
                warnings.Count);

            return ServiceResponse<SubmissionResultResponse>.Failure(errors, warnings);
        }

        _logger.LogInformation(
            "Event data submission validation successful with {WarningCount} warnings",
            warnings.Count);

        // TODO: do something with the validated event results
        // ensure this operation is idempotent

        // Build and return the submission result response
        var response = _resultBuilder.Build(request);

        _logger.LogInformation(
            "Submission completed for {DivisionCount} divisions at {SubmittedAt}",
            response.Divisions.Count,
            response.SubmittedAt);

        return ServiceResponse<SubmissionResultResponse>.Success(response, warnings);
    }
}

