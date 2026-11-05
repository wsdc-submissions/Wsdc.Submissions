using FluentValidation;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;

namespace Wsdc.Submissions.Services.Validators;

/// <summary>
/// Validator for ScoringEntry DTO
/// </summary>
/// <remarks>
/// Score values depend on the round type (callback point values for preliminary rounds,
/// placements for finals), so that rule lives in <see cref="RoundValidator"/>.
/// </remarks>
public class ScoringEntryValidator : AbstractValidator<ScoringEntry>
{
    public ScoringEntryValidator()
    {
        // JUDGE WSDC ID (optional)
        When(x => !string.IsNullOrEmpty(x.JudgeWsdcId), () =>
        {
            RuleFor(x => x.JudgeWsdcId)
                .Must(id => ValidationPatterns.WsdcId().IsMatch(id))
                .WithMessage($"Judge WSDC ID must be 1 to {ValidationConstants.MaxWsdcIdLength} digits")
                .WithErrorCode(ValidationErrorCodes.JudgeIdInvalidFormat);
        });

        // JUDGE NAME
        RuleFor(x => x.JudgeName)
            .NotEmpty()
            .WithMessage("Judge name is required")
            .WithErrorCode(ValidationErrorCodes.JudgeNameRequired);

        RuleFor(x => x.JudgeName)
            .MaximumLength(ValidationConstants.MaxPersonNameLength)
            .WithMessage($"Judge name must not exceed {ValidationConstants.MaxPersonNameLength} characters")
            .WithErrorCode(ValidationErrorCodes.JudgeNameTooLong);

        When(x => !string.IsNullOrEmpty(x.JudgeName), () =>
        {
            RuleFor(x => x.JudgeName)
                .Must(name => ValidationPatterns.PersonName().IsMatch(name))
                .WithMessage("Judge name may contain only letters, spaces, periods, apostrophes and hyphens")
                .WithErrorCode(ValidationErrorCodes.JudgeNameInvalidCharacters);
        });

        // JUDGE TYPE
        RuleFor(x => x.JudgeType)
            .Must(type => Enum.IsDefined(type) && type != JudgeType.Undefined)
            .WithMessage("Judge type must be one of: Judge, ChiefJudge, RawScoreJudge")
            .WithErrorCode(ValidationErrorCodes.JudgeTypeInvalid);

        // SCORE (round-type-specific values checked in RoundValidator)
        RuleFor(x => x.Score)
            .NotEmpty()
            .WithMessage("Score is required")
            .WithErrorCode(ValidationErrorCodes.JudgeScoreRequired);

        RuleFor(x => x.Score)
            .MaximumLength(ValidationConstants.MaxScoreLength)
            .WithMessage($"Score must not exceed {ValidationConstants.MaxScoreLength} characters")
            .WithErrorCode(ValidationErrorCodes.JudgeScoreTooLong);

        // VIOLATION (optional, free text)
        RuleFor(x => x.Violation)
            .MaximumLength(ValidationConstants.MaxViolationLength)
            .WithMessage($"Violation must not exceed {ValidationConstants.MaxViolationLength} characters")
            .WithErrorCode(ValidationErrorCodes.ViolationTooLong);

        // CORRELATION ID (optional)
        RuleFor(x => x.CorrelationId)
            .MaximumLength(ValidationConstants.MaxCorrelationIdLength)
            .WithMessage($"Judge correlation ID must not exceed {ValidationConstants.MaxCorrelationIdLength} characters")
            .WithErrorCode(ValidationErrorCodes.JudgeCorrelationIdTooLong);

        When(x => !string.IsNullOrEmpty(x.CorrelationId), () =>
        {
            RuleFor(x => x.CorrelationId)
                .Must(id => ValidationPatterns.CorrelationId().IsMatch(id!))
                .WithMessage("Judge correlation ID contains unsupported characters")
                .WithErrorCode(ValidationErrorCodes.JudgeCorrelationIdInvalidCharacters);
        });
    }
}
